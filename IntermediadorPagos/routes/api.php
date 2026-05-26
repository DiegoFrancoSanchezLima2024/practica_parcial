<?php

use Illuminate\Support\Facades\Route;
use App\Http\Controllers\AuthController;
use App\Http\Controllers\TransaccionController;
use App\Http\Middleware\JwtMiddleware;

// Rutas Públicas
Route::post('/login', [AuthController::class, 'login']);

// Rutas Protegidas por JWT
Route::middleware([JwtMiddleware::class])->group(function () {
    Route::post('/transaccion', [TransaccionController::class, 'store']);
});
