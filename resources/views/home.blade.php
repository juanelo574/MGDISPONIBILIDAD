<!doctype html>
<html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width,initial-scale=1">
    <title>Home</title>
</head>
<body>
    <h1>Dashboard</h1>

    <p>Bienvenido, {{ auth()->user()->name }} ({{ auth()->user()->role }})</p>

    @if(auth()->user()->isAdmin())
        <p>Eres admin — puedes ver todo.</p>
    @endif

    @if(auth()->user()->isSupervisorTaller())
        <p>Eres supervisor taller — vistas limitadas.</p>
    @endif

    @if(auth()->user()->isSupervisorCampo())
        <p>Eres supervisor campo — vistas limitadas.</p>
    @endif

    <form method="POST" action="{{ route('logout') }}">
        @csrf
        <button type="submit">Logout</button>
    </form>

</body>
</html>
