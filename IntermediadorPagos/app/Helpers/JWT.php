<?php

namespace App\Helpers;

use Exception;

class JWT
{
    /**
     * Encode array to Base64Url
     */
    public static function base64UrlEncode($data)
    {
        return str_replace(['+', '/', '='], ['-', '_', ''], base64_encode($data));
    }

    /**
     * Decode Base64Url to string
     */
    public static function base64UrlDecode($data)
    {
        $remainder = strlen($data) % 4;
        if ($remainder) {
            $padlen = 4 - $remainder;
            $data .= str_repeat('=', $padlen);
        }
        return base64_decode(str_replace(['-', '_'], ['+', '/'], $data));
    }

    /**
     * Encode a payload array into a JWT string signed with secret key
     */
    public static function encode(array $payload, string $secret, string $algo = 'HS256')
    {
        $header = ['alg' => $algo, 'typ' => 'JWT'];
        
        $headerEncoded = self::base64UrlEncode(json_encode($header));
        $payloadEncoded = self::base64UrlEncode(json_encode($payload));
        
        $signature = hash_hmac('sha256', "$headerEncoded.$payloadEncoded", $secret, true);
        $signatureEncoded = self::base64UrlEncode($signature);
        
        return "$headerEncoded.$payloadEncoded.$signatureEncoded";
    }

    /**
     * Decode a JWT string and return payload array if signature is valid and not expired
     */
    public static function decode(string $token, string $secret)
    {
        $parts = explode('.', $token);
        if (count($parts) !== 3) {
            throw new Exception("Formato del token JWT no válido.");
        }
        
        [$headerEncoded, $payloadEncoded, $signatureEncoded] = $parts;
        
        // Verificar firma
        $signature = hash_hmac('sha256', "$headerEncoded.$payloadEncoded", $secret, true);
        $signatureEncodedCheck = self::base64UrlEncode($signature);
        
        if (!hash_equals($signatureEncoded, $signatureEncodedCheck)) {
            throw new Exception("Firma de seguridad JWT no válida.");
        }
        
        $payload = json_decode(self::base64UrlDecode($payloadEncoded), true);
        
        // Verificar fecha de expiración
        if (isset($payload['exp']) && $payload['exp'] < time()) {
            throw new Exception("El token JWT ha expirado.");
        }
        
        return $payload;
    }
}
