<?php

namespace App\Http\Middleware;

use Closure;
use Illuminate\Http\Request;
use Symfony\Component\HttpFoundation\Response;
use App\Helpers\JWT;
use Exception;

class JwtMiddleware
{
    /**
     * Handle an incoming request.
     */
    public function handle(Request $request, Closure $next): Response
    {
        $authHeader = $request->header('Authorization');
        
        if (!$authHeader || !str_starts_with($authHeader, 'Bearer ')) {
            return response()->json(['error' => 'Acceso Denegado. Token JWT no proporcionado en la cabecera.'], 401);
        }

        $token = substr($authHeader, 7);

        try {
            // Usar la clave de la app de Laravel como secreto
            $secret = config('app.key');
            
            // Decodificar y validar el token
            $decoded = JWT::decode($token, $secret);
            
            // Registrar los datos del usuario en el request para controladores posteriores
            $request->attributes->set('jwt_user', $decoded);
            
        } catch (Exception $e) {
            return response()->json(['error' => 'Token JWT no válido o expirado: ' . $e->getMessage()], 401);
        }

        return $next($request);
    }
}
