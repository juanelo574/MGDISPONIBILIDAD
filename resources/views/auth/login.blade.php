<!doctype html>
<html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width,initial-scale=1">
    <title>Login</title>
    <link rel="stylesheet" href="{{ asset('css/app.css') }}">
</head>
<body>
    <div class="auth-wrap">
        <div class="brand">
            <div class="logo" aria-hidden="true"></div>
            <div class="title">Ingenio Magdalena</div>
        </div>

        <h1>Iniciar sesión</h1>

        @if(session('status'))
            <div class="notice">{{ session('status') }}</div>
        @endif

        @if($errors->any())
            <div class="error">{{ $errors->first() }}</div>
        @endif

        <form method="POST" action="{{ route('login.post') }}">
            @csrf
            <div class="form-row">
                <label for="email">Correo electrónico</label>
                <input id="email" type="email" name="email" value="{{ old('email') }}" required autofocus>
            </div>

            <div class="form-row">
                <label for="password">Contraseña</label>
                <input id="password" type="password" name="password" required>
            </div>

            <div class="form-row">
                <label><input type="checkbox" name="remember"> Recuérdame</label>
            </div>

            <div class="form-actions">
                <button class="btn" type="submit">Entrar</button>
                <a class="btn secondary" href="{{ route('password.request') }}">Recuperar contraseña</a>
            </div>
        </form>
    </div>
</body>
</html>
