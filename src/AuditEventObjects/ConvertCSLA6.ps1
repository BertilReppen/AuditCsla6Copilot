# CSLA 6.x Bulk Conversion Script
# Converts legacy CSLA patterns to modern DI patterns

param(
    [string]$ProjectPath = "C:\Ap\AperturaProjects2008\BusinessLogic2025_V6\FhirFactory\FhirBusinessObjects",
    [switch]$DryRun = $false
)

Write-Host "Starting CSLA 6.x Conversion..." -ForegroundColor Green
Write-Host "Project Path: $ProjectPath" -ForegroundColor Yellow
if ($DryRun) { Write-Host "DRY RUN MODE - No files will be modified" -ForegroundColor Cyan }

# Get all C# files
$csFiles = Get-ChildItem -Path $ProjectPath -Filter "*.cs" -Recurse
Write-Host "Found $($csFiles.Count) C# files to process" -ForegroundColor Yellow

$processedFiles = 0
$modifiedFiles = 0

foreach ($file in $csFiles) {
    $processedFiles++
    Write-Progress -Activity "Processing CSLA Files" -Status "Processing $($file.Name)" -PercentComplete (($processedFiles / $csFiles.Count) * 100)
    
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content
    $modified = $false
    
    # Skip if already processed (contains IDataPortal<)
    if ($content -like "*IDataPortal<*") {
        continue
    }
    
    # 1. Fix DataPortal declarations in properties and fields
    # Pattern: DataPortal _dataPortal -> IDataPortal<ThisClass> _dataPortal
    $className = [System.IO.Path]::GetFileNameWithoutExtension($file.Name)
    
    # Remove common suffixes to get base class name
    $baseClassName = $className -replace "(Command|List|Ed|Root|Item|Generated)$", ""
    
    # Fix field declarations
    if ($content -match "DataPortal\s+_?dataPortal") {
        $content = $content -replace "DataPortal\s+(_?dataPortal)", "IDataPortal<$baseClassName> `$1"
        $modified = $true
    }
    
    # Fix property declarations  
    if ($content -match "DataPortal\s+DataPortal\s*{") {
        $content = $content -replace "DataPortal\s+(DataPortal\s*{)", "IDataPortal<$baseClassName> `$1"
        $modified = $true
    }
    
    # 2. Fix generic DataPortal usage
    # Pattern: DataPortal<T> -> IDataPortal<T> (already has generics)
    if ($content -match "DataPortal<([^>]+)>") {
        $content = $content -replace "DataPortal<([^>]+)>", "IDataPortal<`$1>"
        $modified = $true
    }
    
    # 3. Fix non-generic DataPortal usage in method calls
    # Pattern: new DataPortal() -> need to inject IDataPortal<T>
    if ($content -match "new\s+DataPortal\s*\(\s*\)") {
        # This is more complex - needs manual review
        Write-Host "WARNING: Found 'new DataPortal()' in $($file.Name) - needs manual review" -ForegroundColor Red
    }
    
    # 4. Fix command constructors - add DI parameter
    if ($file.Name -like "*Command.cs" -and $content -match "class\s+\w+\s*:\s*CommandBase") {
        # Look for parameterless constructors
        if ($content -match "public\s+$baseClassName\s*\(\s*\)") {
            $content = $content -replace "(public\s+$baseClassName\s*\(\s*\))", "private $baseClassName() { } // Legacy constructor`r`n        public $baseClassName(IDataPortal<$baseClassName> dataPortal) { DataPortal = dataPortal; }"
            $modified = $true
        }
    }
    
    # 5. Fix factory method calls that need DataPortal parameter
    # Pattern: SomeClass.Method() -> SomeClass.Method(dataPortal)
    if ($content -match "\.New\w*\([^)]*\)\s*;") {
        # This needs more sophisticated parsing - mark for manual review
        if ($content -match "\.New\w*\(\s*\)") {
            Write-Host "INFO: Found factory method calls in $($file.Name) - may need DataPortal parameter" -ForegroundColor Yellow
        }
    }
    
    # 6. Fix using statements
    if ($content -notmatch "using Csla;") {
        $content = "using Csla;`r`n" + $content
        $modified = $true
    }
    
    # 7. Save file if modified
    if ($modified -and -not $DryRun) {
        Set-Content -Path $file.FullName -Value $content -Encoding UTF8
        $modifiedFiles++
        Write-Host "Modified: $($file.Name)" -ForegroundColor Green
    }
    elseif ($modified -and $DryRun) {
        Write-Host "Would modify: $($file.Name)" -ForegroundColor Cyan
        $modifiedFiles++
    }
}

Write-Host "`nConversion Summary:" -ForegroundColor Green
Write-Host "Files processed: $processedFiles" -ForegroundColor White
Write-Host "Files modified: $modifiedFiles" -ForegroundColor White

if ($DryRun) {
    Write-Host "`nRun without -DryRun parameter to apply changes" -ForegroundColor Cyan
} else {
    Write-Host "`nConversion complete. Please run 'dotnet build' to check for remaining errors." -ForegroundColor Green
}
