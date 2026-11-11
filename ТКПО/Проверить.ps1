$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath $PSScriptRoot
$apps = @{
    3 = @('ArticleBuilder', 'CinemaFactory', 'TetrisFactory')
    4 = @('StructuralClient')
    5 = @('ElevatorClient')
    6 = @('ElevatorMvc')
}
foreach ($lab in 3..6) {
    dotnet build "ЛР$lab/src/Lab$lab.sln" -c Release --nologo -m:1
    if ($LASTEXITCODE -ne 0) { throw "Ошибка сборки ЛР$lab" }
    foreach ($app in $apps[$lab]) {
        dotnet run --project "ЛР$lab/src/$app" -c Release --no-build -- --test
        if ($LASTEXITCODE -ne 0) { throw "Ошибка проверок $app" }
    }
}
