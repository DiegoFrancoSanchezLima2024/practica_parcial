<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Hash;
use Illuminate\Support\Facades\DB;
use App\Helpers\JWT;

class AuthController extends Controller
{
    /**
     * Autenticación de Comercio y generación de Token JWT.
     */
    public function login(Request $request)
    {
        $request->validate([
            'email' => 'required|email',
            'password' => 'required',
        ]);

        $email = $request->input('email');
        $password = $request->input('password');

        // Buscar al comercio en la base de datos
        $user = DB::table('users')->where('email', $email)->first();

        if (!$user || !Hash::check($password, $user->password)) {
            return response()->json([
                'error' => 'Credenciales inválidas. Verifica tu correo o contraseña.'
            ], 401);
        }

        // Generar payload
        $issuedAt = time();
        $expirationTime = $issuedAt + 7200; // Vence en 2 horas

        $payload = [
            'sub' => $user->id,
            'name' => $user->name,
            'email' => $user->email,
            'iat' => $issuedAt,
            'exp' => $expirationTime
        ];

        // Obtener el secreto
        $secret = config('app.key');

        // Generar el token
        $token = JWT::encode($payload, $secret);

        return response()->json([
            'mensaje' => 'Autenticación exitosa',
            'token' => $token,
            'expires_in' => 7200
        ]);
    }
}
