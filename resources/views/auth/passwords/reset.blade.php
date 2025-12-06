<!doctype html>
<html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width,initial-scale=1">
    <title>Reset Password</title>
    <link rel="stylesheet" href="{{ asset('css/app.css') }}">
</head>
<body>
    <div class="auth-wrap">
        <div class="brand">
            <div class="logo" aria-hidden="true"></div>
            <div class="title">Ingenio Magdalena</div>
        </div>

        <h1>Restablecer contraseña</h1>

        @if($errors->any())
            <div class="error">{{ $errors->first() }}</div>
        @endif

        <form method="POST" action="{{ route('password.update') }}">
            @csrf
            <input type="hidden" name="token" value="{{ $token }}">

            <div class="form-row">
                <label for="email">Correo electrónico</label>
                <input id="email" type="email" name="email" value="{{ $email ?? old('email') }}" required>
            </div>

            <div class="form-row">
                <label for="password">Nueva contraseña</label>
                <input id="password" type="password" name="password" required>
            </div>

            <div class="form-row">
                <label for="password_confirmation">Confirmar contraseña</label>
                <input id="password_confirmation" type="password" name="password_confirmation" required>
            </div>

            <div class="form-actions">
                <button class="btn" type="submit">Restablecer</button>
                <a class="btn secondary" href="{{ route('login') }}">Volver</a>
            </div>
        </form>
    </div>
</body>
</html>
