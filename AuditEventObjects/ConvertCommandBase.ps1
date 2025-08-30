param(
    [string]$ProjectPath = "c:\Ap\AperturaProjects2008\BusinessLogic2025_V6\FhirFactory\FhirBusinessObjects",
    [switch]$DryRun = $false
)

Write-Host "Converting CommandBase classes to CSLA 6.x Manual DI pattern..." -ForegroundColor Green
Write-Host "Project Path: $ProjectPath" -ForegroundColor Yellow
Write-Host "Dry Run Mode: $DryRun" -ForegroundColor Yellow

# Find all .cs files that contain CommandBase inheritance
$commandFiles = Get-ChildItem -Path $ProjectPath -Recurse -Filter "*.cs" | 
    Where-Object { 
        $content = Get-Content $_.FullName -Raw -ErrorAction SilentlyContinue
        $content -and $content -match ": CommandBase<"
    }

Write-Host "Found $($commandFiles.Count) CommandBase files to convert:" -ForegroundColor Cyan
foreach ($file in $commandFiles) {
    Write-Host "  - $($file.FullName.Replace($ProjectPath, ''))" -ForegroundColor Gray
}

if ($DryRun) {
    Write-Host "`nDRY RUN MODE - No files will be modified" -ForegroundColor Yellow
    return
}

$convertedCount = 0
$errorCount = 0

foreach ($file in $commandFiles) {
    try {
        Write-Host "`nProcessing: $($file.Name)" -ForegroundColor White
        
        $content = Get-Content $file.FullName -Raw
        $originalContent = $content
        
        # Pattern 1: Convert DataPortal.Execute<T>(cmd) to dataPortal.Execute(cmd)
        $pattern1 = 'DataPortal\.Execute<([^>]+)>\(([^)]+)\)'
        $replacement1 = 'dataPortal.Execute($2)'
        if ($content -match $pattern1) {
            $content = $content -replace $pattern1, $replacement1
            Write-Host "  ✓ Updated DataPortal.Execute calls" -ForegroundColor Green
        }
        
        # Pattern 2: Add IDataPortal<T> parameter to Execute methods
        $executePattern = '(public static \w+ Execute)\(([^)]*)\)'
        $matches = [regex]::Matches($content, $executePattern)
        foreach ($match in $matches) {
            $methodSignature = $match.Groups[1].Value
            $parameters = $match.Groups[2].Value.Trim()
            
            # Extract the class name from the file
            $classNamePattern = 'public partial class (\w+) : CommandBase<\1>'
            if ($content -match $classNamePattern) {
                $className = $matches[0].Groups[1].Value
                $newParameter = "IDataPortal<$className> dataPortal"
                
                if ($parameters) {
                    $newParameters = "$newParameter, $parameters"
                } else {
                    $newParameters = $newParameter
                }
                
                $oldMethodDeclaration = "$methodSignature($parameters)"
                $newMethodDeclaration = "$methodSignature($newParameters)"
                
                $content = $content.Replace($oldMethodDeclaration, $newMethodDeclaration)
                Write-Host "  ✓ Updated Execute method signature for $className" -ForegroundColor Green
            }
        }
        
        # Pattern 3: Convert async DataPortal calls
        $asyncPattern = 'DataPortal\.ExecuteAsync<([^>]+)>\(([^)]+)\)'
        $asyncReplacement = 'dataPortal.ExecuteAsync($2)'
        if ($content -match $asyncPattern) {
            $content = $content -replace $asyncPattern, $asyncReplacement
            Write-Host "  ✓ Updated DataPortal.ExecuteAsync calls" -ForegroundColor Green
        }
        
        # Pattern 4: Add IDataPortal<T> parameter to ExecuteAsync methods
        $executeAsyncPattern = '(public static async Task<\w+> ExecuteAsync)\(([^)]*)\)'
        $asyncMatches = [regex]::Matches($content, $executeAsyncPattern)
        foreach ($match in $asyncMatches) {
            $methodSignature = $match.Groups[1].Value
            $parameters = $match.Groups[2].Value.Trim()
            
            # Extract the class name from the file
            $classNamePattern = 'public partial class (\w+) : CommandBase<\1>'
            if ($content -match $classNamePattern) {
                $className = $matches[0].Groups[1].Value
                $newParameter = "IDataPortal<$className> dataPortal"
                
                if ($parameters) {
                    $newParameters = "$newParameter, $parameters"
                } else {
                    $newParameters = $newParameter
                }
                
                $oldMethodDeclaration = "$methodSignature($parameters)"
                $newMethodDeclaration = "$methodSignature($newParameters)"
                
                $content = $content.Replace($oldMethodDeclaration, $newMethodDeclaration)
                Write-Host "  ✓ Updated ExecuteAsync method signature for $className" -ForegroundColor Green
            }
        }
        
        # Only write if content changed
        if ($content -ne $originalContent) {
            Set-Content -Path $file.FullName -Value $content -Encoding UTF8
            $convertedCount++
            Write-Host "  ✓ File converted successfully" -ForegroundColor Green
        } else {
            Write-Host "  - No changes needed" -ForegroundColor Yellow
        }
        
    } catch {
        Write-Host "  ✗ Error processing file: $($_.Exception.Message)" -ForegroundColor Red
        $errorCount++
    }
}
}

Write-Host "`n=== CONVERSION SUMMARY ===" -ForegroundColor Cyan
Write-Host "Files processed: $($commandFiles.Count)" -ForegroundColor White
Write-Host "Files converted: $convertedCount" -ForegroundColor Green
Write-Host "Errors: $errorCount" -ForegroundColor $(if($errorCount -gt 0){'Red'}else{'Green'})

if ($convertedCount -gt 0) {
    Write-Host "`nConversion completed! Run a build to check for any remaining issues." -ForegroundColor Green
    Write-Host "Remember to update all callers of these Execute methods to pass IDataPortal<T> parameter." -ForegroundColor Yellow
}
