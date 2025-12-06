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

        <h1>Enviar enlace de recuperación</h1>

        @if(session('status'))
            <div class="notice">{{ session('status') }}</div>
        @endif

        @if($errors->any())
            <div class="error">{{ $errors->first() }}</div>
        @endif

        <form method="POST" action="{{ route('password.email') }}">
            @csrf
            <div class="form-row">
                <label for="email">Correo electrónico</label>
                <input id="email" type="email" name="email" required>
            </div>
            <div class="form-actions">
                <button class="btn" type="submit">Enviar enlace</button>
                <a class="btn secondary" href="{{ route('login') }}">Volver</a>
            </div>
        </form>
    </div>
</body>
</html>
