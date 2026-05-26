<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\DB;
use Exception;

class TransaccionController extends Controller
{
    private const BNB_API_URL = 'http://localhost:8001/api/cuenta';
    private const ECO_GRAPHQL_URL = 'http://localhost:8002/graphql';

    /**
     * Procesar una transacción de pago interbancario (REST + GraphQL).
     */
    public function store(Request $request)
    {
        $request->validate([
            'fecha' => 'required',
            'cuentaOrigen' => 'required|string',
            'cuentaDestino' => 'required|string',
            'monto' => 'required|numeric|min:0.01',
        ]);

        $fecha = $request->input('fecha');
        $cuentaOrigen = $request->input('cuentaOrigen');
        $cuentaDestino = $request->input('cuentaDestino');
        $monto = (float) $request->input('monto');

        try {
            // -------------------------------------------------------------
            // 1. OBTENER SALDO DE CUENTA DE ORIGEN
            // -------------------------------------------------------------
            $saldoOrigen = $this->getCuentaSaldo($cuentaOrigen);
            if ($saldoOrigen === null) {
                return $this->registrarFalla($fecha, $cuentaOrigen, $cuentaDestino, $monto, 'Cuenta de origen no encontrada en el banco respectivo.');
            }

            // -------------------------------------------------------------
            // 2. OBTENER SALDO DE CUENTA DE DESTINO
            // -------------------------------------------------------------
            $saldoDestino = $this->getCuentaSaldo($cuentaDestino);
            if ($saldoDestino === null) {
                return $this->registrarFalla($fecha, $cuentaOrigen, $cuentaDestino, $monto, 'Cuenta de destino no encontrada en el banco respectivo.');
            }

            // -------------------------------------------------------------
            // 3. VERIFICAR FONDOS INSUFICIENTES
            // -------------------------------------------------------------
            if ($saldoOrigen < $monto) {
                return $this->registrarFalla($fecha, $cuentaOrigen, $cuentaDestino, $monto, 'Fondos insuficientes en la cuenta de origen.');
            }

            // -------------------------------------------------------------
            // 4. EJECUTAR TRANSFERENCIA (DÉBITO Y CRÉDITO)
            // -------------------------------------------------------------
            // A. Debitar de la cuenta de origen
            $debitoExitoso = $this->updateCuentaSaldo($cuentaOrigen, -$monto, $saldoOrigen);
            if (!$debitoExitoso) {
                throw new Exception('Error interno al intentar debitar de la cuenta de origen.');
            }

            // B. Acreditar a la cuenta de destino
            $creditoExitoso = $this->updateCuentaSaldo($cuentaDestino, $monto, $saldoDestino);
            if (!$creditoExitoso) {
                // Hacemos rollback manual del débito en caso de falla en el crédito (Consistencia)
                $this->updateCuentaSaldo($cuentaOrigen, $monto, $saldoOrigen - $monto);
                throw new Exception('Error interno al intentar acreditar a la cuenta de destino.');
            }

            // -------------------------------------------------------------
            // 5. REGISTRAR TRANSACCIÓN EXITOSA EN BD LOCAL
            // -------------------------------------------------------------
            $transaccionId = DB::table('transacciones')->insertGetId([
                'fecha' => $fecha,
                'cuenta_origen' => $cuentaOrigen,
                'cuenta_destino' => $cuentaDestino,
                'monto' => $monto,
                'resultado' => 'EXITOSO',
                'detalles' => "Transferencia exitosa de Bs $monto desde $cuentaOrigen hacia $cuentaDestino.",
                'created_at' => now(),
                'updated_at' => now()
            ]);

            return response()->json([
                'mensaje' => 'Transacción procesada con éxito.',
                'transaccion_id' => $transaccionId,
                'cuenta_origen' => $cuentaOrigen,
                'cuenta_destino' => $cuentaDestino,
                'monto' => $monto,
                'resultado' => 'EXITOSO',
                'detalles' => "Transferencia interbancaria liquidada de forma consistente."
            ]);

        } catch (Exception $e) {
            return $this->registrarFalla($fecha, $cuentaOrigen, $cuentaDestino, $monto, 'Error técnico: ' . $e->getMessage());
        }
    }

    /**
     * Consultar el saldo de una cuenta según su prefijo (1 = BNB, 2 = Banco Económico).
     */
    private function getCuentaSaldo(string $cuenta): ?float
    {
        if (str_starts_with($cuenta, '1')) {
            // BANCO BNB (REST API GET)
            try {
                $response = Http::timeout(3)->get(self::BNB_API_URL . '/' . $cuenta);
                if ($response->successful()) {
                    return (float) $response->json('saldo');
                }
            } catch (Exception $e) {
                throw new Exception('No se pudo conectar al servicio REST del BNB: ' . $e->getMessage());
            }
        } elseif (str_starts_with($cuenta, '2')) {
            // BANCO ECONÓMICO (GraphQL Query)
            try {
                $query = 'query { cuenta(cuenta: "' . $cuenta . '") { saldo } }';
                $response = Http::timeout(3)->post(self::ECO_GRAPHQL_URL, [
                    'query' => $query
                ]);
                
                if ($response->successful()) {
                    $data = $response->json('data.cuenta');
                    if ($data !== null) {
                        return (float) $data['saldo'];
                    }
                }
            } catch (Exception $e) {
                throw new Exception('No se pudo conectar al servicio GraphQL del Banco Económico: ' . $e->getMessage());
            }
        }

        return null;
    }

    /**
     * Actualizar el saldo de una cuenta (1 = BNB, 2 = Banco Económico).
     */
    private function updateCuentaSaldo(string $cuenta, float $monto, float $saldoActual): bool
    {
        if (str_starts_with($cuenta, '1')) {
            // BANCO BNB (REST API PUT)
            // Para BNB, actualizamos el saldo absoluto enviándole la nueva representación del recurso
            $nuevoSaldo = $saldoActual + $monto;
            try {
                $response = Http::timeout(3)->put(self::BNB_API_URL . '/' . $cuenta, [
                    'saldo' => $nuevoSaldo
                ]);
                return $response->successful();
            } catch (Exception $e) {
                throw new Exception('Error al actualizar saldo en BNB: ' . $e->getMessage());
            }
        } elseif (str_starts_with($cuenta, '2')) {
            // BANCO ECONÓMICO (GraphQL Mutation)
            // Para Banco Económico, pasamos la mutación indicando la variación (+monto o -monto)
            try {
                $mutation = 'mutation { actualizarSaldo(cuenta: "' . $cuenta . '", monto: ' . $monto . ') { cuenta } }';
                $response = Http::timeout(3)->post(self::ECO_GRAPHQL_URL, [
                    'query' => $mutation
                ]);
                
                // Si hay errores en GraphQL, vendrán en el campo 'errors'
                if ($response->successful()) {
                    $errors = $response->json('errors');
                    if ($errors !== null && count($errors) > 0) {
                        throw new Exception($errors[0]['message']);
                    }
                    return $response->json('data.actualizarSaldo') !== null;
                }
            } catch (Exception $e) {
                throw new Exception('Error al actualizar saldo en Banco Económico: ' . $e->getMessage());
            }
        }

        return false;
    }

    /**
     * Helper para registrar la falla en BD y retornar un error 400.
     */
    private function registrarFalla(string $fecha, string $cuentaOrigen, string $cuentaDestino, float $monto, string $errorMsg)
    {
        DB::table('transacciones')->insert([
            'fecha' => $fecha,
            'cuenta_origen' => $cuentaOrigen,
            'cuenta_destino' => $cuentaDestino,
            'monto' => $monto,
            'resultado' => 'FALLIDO',
            'detalles' => $errorMsg,
            'created_at' => now(),
            'updated_at' => now()
        ]);

        return response()->json([
            'error' => $errorMsg
        ], 400);
    }
}
