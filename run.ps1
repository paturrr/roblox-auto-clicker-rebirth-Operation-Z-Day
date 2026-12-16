$ErrorActionPreference = 'Stop'
$code = Get-Content (Join-Path $PSScriptRoot 'AutoClicker.cs') -Raw -Encoding UTF8
$cp = New-Object System.CodeDom.Compiler.CompilerParameters
$cp.GenerateInMemory = $true
'System.dll','System.Drawing.dll','System.Windows.Forms.dll' | ForEach-Object { [void]$cp.ReferencedAssemblies.Add($_) }
$res = (New-Object Microsoft.CSharp.CSharpCodeProvider).CompileAssemblyFromSource($cp, $code)
if ($res.Errors.HasErrors) { throw ($res.Errors | Out-String) }
$m = $res.CompiledAssembly.GetType('RobloxAutoClicker.Program').GetMethod('Main', [System.Reflection.BindingFlags]'Static,NonPublic,Public')
exit ($m.Invoke($null, (,([string[]]$args))))
