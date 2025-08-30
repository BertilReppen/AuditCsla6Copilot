# CSLA 6.x Collection Conversion Script
# Converts legacy CSLA collection patterns to modern DI patterns

param(
    [string]$ProjectPath = "C:\Ap\AperturaProjects2008\BusinessLogic2025_V6\FhirFactory\FhirBusinessObjects",
    [switch]$DryRun = $true,
    [string]$Pattern = "*/Collections/*.cs"
)

Write-Host "Starting CSLA 6.x Collection Conversion..." -ForegroundColor Green
Write-Host "Project Path: $ProjectPath" -ForegroundColor Yellow
if ($DryRun) { Write-Host "DRY RUN MODE - No files will be modified" -ForegroundColor Cyan }

# Get collection files only
$csFiles = Get-ChildItem -Path $ProjectPath -Filter "*.cs" -Recurse | Where-Object { $_.DirectoryName -like "*Collections*" }
Write-Host "Found $($csFiles.Count) collection files to process" -ForegroundColor Yellow

$processedFiles = 0
$modifiedFiles = 0

foreach ($file in $csFiles) {
    $processedFiles++
    Write-Progress -Activity "Processing Collection Files" -Status "Processing $($file.Name)" -PercentComplete (($processedFiles / $csFiles.Count) * 100)
    
    $content = Get-Content $file.FullName -Raw
    $originalContent = $content
    $modified = $false
    
    # Skip if already processed (contains IDataPortal< or IChildDataPortal<)
    if ($content -like "*IDataPortal<*" -or $content -like "*IChildDataPortal<*") {
        continue
    }
    
    Write-Host "Processing: $($file.Name)" -ForegroundColor White
    
    # Collection-specific transformations:
    
    # 1. Fix static factory method signatures for NewList methods
    if ($content -match "internal static \w+ NewList\(\s*\)") {
        $className = [regex]::Match($content, "class\s+(\w+)\s*:").Groups[1].Value
        if ($className) {
            $content = $content -replace "internal static (\w+) NewList\(\s*\)", "internal static `$1 NewList(IChildDataPortal<`$1> dataPortal)"
            $content = $content -replace "return DataPortal\.CreateChild<(\w+)>\(\s*\);", "return dataPortal.CreateChild();"
            $modified = $true
            Write-Host "  - Updated NewList method signature" -ForegroundColor Gray
        }
    }
    
    # 2. Fix static factory method signatures for GetBy methods
    if ($content -match "internal static \w+ GetBy\w+\(([^)]+)\)") {
        $className = [regex]::Match($content, "class\s+(\w+)\s*:").Groups[1].Value
        if ($className) {
            # Update GetBy method signatures to include dataPortal parameter
            $content = $content -replace "internal static (\w+) (GetBy\w+)\(([^)]+)\)", "internal static `$1 `$2(IDataPortal<`$1> dataPortal, `$3)"
            $content = $content -replace "return DataPortal\.Fetch<(\w+)>\(", "return dataPortal.Fetch("
            $modified = $true
            Write-Host "  - Updated GetBy method signatures" -ForegroundColor Gray
        }
    }
    
    # 3. Fix GetByCriteria method signature
    if ($content -match "internal static \w+ GetByCriteria\(([^)]+)\)") {
        $className = [regex]::Match($content, "class\s+(\w+)\s*:").Groups[1].Value
        if ($className) {
            $content = $content -replace "internal static (\w+) GetByCriteria\(([^)]+)\)", "internal static `$1 GetByCriteria(IChildDataPortal<`$1> dataPortal, `$2)"
            $content = $content -replace "return DataPortal\.FetchChild<(\w+)>\(", "return dataPortal.FetchChild("
            $modified = $true
            Write-Host "  - Updated GetByCriteria method signature" -ForegroundColor Gray
        }
    }
    
    # 4. Fix GetAll method signature
    if ($content -match "internal static \w+ GetAll\(\s*\)") {
        $className = [regex]::Match($content, "class\s+(\w+)\s*:").Groups[1].Value
        if ($className) {
            $content = $content -replace "internal static (\w+) GetAll\(\s*\)", "internal static `$1 GetAll(IDataPortal<`$1> dataPortal)"
            $content = $content -replace "return DataPortal\.Fetch<(\w+)>\(", "return dataPortal.Fetch("
            $modified = $true
            Write-Host "  - Updated GetAll method signature" -ForegroundColor Gray
        }
    }
    
    # 5. Fix async method signatures
    if ($content -match "internal static async Task<\w+> (\w+)Async\(([^)]*)\)") {
        $className = [regex]::Match($content, "class\s+(\w+)\s*:").Groups[1].Value
        if ($className) {
            # Update async factory methods
            $content = $content -replace "internal static async Task<(\w+)> NewListAsync\(\s*\)", "internal static async Task<`$1> NewListAsync(IChildDataPortal<`$1> dataPortal)"
            $content = $content -replace "return await DataPortal\.CreateAsync<(\w+)>\(\s*\);", "return await dataPortal.CreateChildAsync();"
            
            # Update async GetBy methods
            $content = $content -replace "internal static async Task<(\w+)> (GetBy\w+)Async\(([^)]+)\)", "internal static async Task<`$1> `$2Async(IDataPortal<AsyncChildLoader<`$1>> dataPortal, `$3)"
            $content = $content -replace "return await DataPortal\.FetchAsync<AsyncChildLoader<(\w+)>>\(([^)]+)\)\.ContinueWith\(t => t\.Result\.Child\);", "return (await dataPortal.FetchAsync(`$2)).Child;"
            
            # Update async GetByCriteria methods  
            $content = $content -replace "internal static async Task<(\w+)> GetByCriteriaAsync\(([^)]+)\)", "internal static async Task<`$1> GetByCriteriaAsync(IDataPortal<AsyncChildLoader<`$1>> dataPortal, `$2)"
            
            # Update async GetAll methods
            $content = $content -replace "internal static async Task<(\w+)> GetAllAsync\(\s*\)", "internal static async Task<`$1> GetAllAsync(IDataPortal<AsyncChildLoader<`$1>> dataPortal)"
            
            $modified = $true
            Write-Host "  - Updated async method signatures" -ForegroundColor Gray
        }
    }
    
    # 6. Fix AddNewCore method to use dependency injection
    if ($content -match "protected override \w+ AddNewCore\(\s*\)") {
        $childClassName = [regex]::Match($content, "BusinessListBase<\w+,\s*(\w+)>").Groups[1].Value
        if ($childClassName) {
            # Update AddNewCore method
            $content = $content -replace "(\w+) item = FhirBusinessObjects\.(\w+)\.New\w+\(\s*\);", "var childDataPortal = ApplicationContext.GetRequiredService<IChildDataPortal<`$2>>();`r`n            `$1 item = FhirBusinessObjects.`$2.New`$2(childDataPortal);"
            $content = $content -replace "item = FhirBusinessObjects\.(\w+)\.New\w+\(\s*\);", "item = FhirBusinessObjects.`$1.New`$1(childDataPortal);"
            $modified = $true
            Write-Host "  - Updated AddNewCore method" -ForegroundColor Gray
        }
    }
    
    # 7. Fix AddNewCoreAsync method
    if ($content -match "protected async Task<\w+> AddNewCoreAsync\(\s*\)") {
        $childClassName = [regex]::Match($content, "BusinessListBase<\w+,\s*(\w+)>").Groups[1].Value
        if ($childClassName) {
            $content = $content -replace "return await FhirBusinessObjects\.(\w+)\.New\w+Async\(\s*\)\.ContinueWith", "var childDataPortal = ApplicationContext.GetRequiredService<IChildDataPortal<`$1>>();`r`n            return await FhirBusinessObjects.`$1.New`$1Async(childDataPortal).ContinueWith"
            $modified = $true
            Write-Host "  - Updated AddNewCoreAsync method" -ForegroundColor Gray
        }
    }
    
    # Save file if modified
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

Write-Host "`nCollection Conversion Summary:" -ForegroundColor Green
Write-Host "Files processed: $processedFiles" -ForegroundColor White
Write-Host "Files modified: $modifiedFiles" -ForegroundColor White

if ($DryRun) {
    Write-Host "`nRun without -DryRun parameter to apply changes" -ForegroundColor Cyan
} else {
    Write-Host "`nCollection conversion complete. Please run 'dotnet build' to check for remaining errors." -ForegroundColor Green
    Write-Host "Next: Convert entity/root objects and update all factory method callers." -ForegroundColor Yellow
}
