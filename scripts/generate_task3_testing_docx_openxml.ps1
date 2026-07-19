$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$outPath = Join-Path $root 'docs\Task_3_Test_Plan_and_Test_Cases.docx'

$env:COZY_TASK3_DATA_ONLY = '1'
. (Join-Path $PSScriptRoot 'generate_task3_testing_docx.ps1')
Remove-Item Env:\COZY_TASK3_DATA_ONLY -ErrorAction SilentlyContinue

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Escape-XmlText {
    param([string]$Text)
    return [System.Security.SecurityElement]::Escape(($Text -as [string]))
}

function New-Run {
    param(
        [string]$Text,
        [switch]$Bold,
        [switch]$Underline
    )

    $props = ''
    if ($Bold -or $Underline) {
        $boldXml = if ($Bold) { '<w:b/>' } else { '' }
        $underlineXml = if ($Underline) { '<w:u w:val="single"/>' } else { '' }
        $props = "<w:rPr>$boldXml$underlineXml</w:rPr>"
    }

    return "<w:r>$props<w:t xml:space=""preserve"">$(Escape-XmlText $Text)</w:t></w:r>"
}

function New-Paragraph {
    param(
        [string]$Text = '',
        [string]$Style = 'Normal',
        [switch]$Center,
        [switch]$Bold,
        [switch]$Underline,
        [switch]$PageBreak
    )

    $pPrItems = @()
    if ($Style -ne 'Normal') {
        $pPrItems += "<w:pStyle w:val=""$Style""/>"
    }
    if ($Center) {
        $pPrItems += '<w:jc w:val="center"/>'
    }
    $pPr = if ($pPrItems.Count -gt 0) { "<w:pPr>$($pPrItems -join '')</w:pPr>" } else { '' }

    $breakXml = if ($PageBreak) { '<w:r><w:br w:type="page"/></w:r>' } else { '' }
    $runXml = if ($Text.Length -gt 0) { New-Run -Text $Text -Bold:$Bold -Underline:$Underline } else { '' }
    return "<w:p>$pPr$breakXml$runXml</w:p>"
}

function New-Cell {
    param(
        [string]$Text,
        [int]$Width = 2400,
        [switch]$Bold
    )

    $paragraphs = @()
    $parts = ($Text -as [string]) -split "`r?`n"
    foreach ($part in $parts) {
        $paragraphs += New-Paragraph -Text $part -Bold:$Bold
    }

    return "<w:tc><w:tcPr><w:tcW w:w=""$Width"" w:type=""dxa""/><w:vAlign w:val=""top""/></w:tcPr>$($paragraphs -join '')</w:tc>"
}

function New-Table {
    param(
        [array]$Rows,
        [int[]]$Widths
    )

    $gridCols = foreach ($width in $Widths) { "<w:gridCol w:w=""$width""/>" }
    $rowXml = @()

    for ($r = 0; $r -lt $Rows.Count; $r++) {
        $cells = @()
        for ($c = 0; $c -lt $Rows[$r].Count; $c++) {
            $isHeader = $r -eq 0
            $cells += New-Cell -Text $Rows[$r][$c] -Width $Widths[$c] -Bold:$isHeader
        }
        $rowXml += "<w:tr>$($cells -join '')</w:tr>"
    }

    return @"
<w:tbl>
  <w:tblPr>
    <w:tblW w:w="0" w:type="auto"/>
    <w:tblBorders>
      <w:top w:val="single" w:sz="4" w:space="0" w:color="000000"/>
      <w:left w:val="single" w:sz="4" w:space="0" w:color="000000"/>
      <w:bottom w:val="single" w:sz="4" w:space="0" w:color="000000"/>
      <w:right w:val="single" w:sz="4" w:space="0" w:color="000000"/>
      <w:insideH w:val="single" w:sz="4" w:space="0" w:color="000000"/>
      <w:insideV w:val="single" w:sz="4" w:space="0" w:color="000000"/>
    </w:tblBorders>
    <w:tblCellMar>
      <w:top w:w="80" w:type="dxa"/>
      <w:left w:w="80" w:type="dxa"/>
      <w:bottom w:w="80" w:type="dxa"/>
      <w:right w:w="80" w:type="dxa"/>
    </w:tblCellMar>
  </w:tblPr>
  <w:tblGrid>$($gridCols -join '')</w:tblGrid>
  $($rowXml -join "`n  ")
</w:tbl>
"@
}

function New-TestPlanRows {
    $rows = @()
    $rows += ,@('No', 'Test Case Id', 'Test Case Name', 'Test Steps', 'Test Data', 'Expected Results', 'Test Result')
    for ($i = 0; $i -lt $testCases.Count; $i++) {
        $case = $testCases[$i]
        $rows += ,@([string]($i + 1), $case.Id, $case.Name, $case.Steps, $case.Data, $case.Expected, $case.Result)
    }
    return $rows
}

function New-DetailTable {
    param($Case)

    $rows = @(
        @('Test Case ID', $Case.Id),
        @('Test Objectives', $Case.Name),
        @('Test Data', $Case.Data),
        @('Expected Results', $Case.Expected),
        @('Actual results', $Case.Actual),
        @('Conclusion', $Case.Result),
        @('Screenshot', $Case.Evidence)
    )

    return New-Table -Rows $rows -Widths @(2200, 7200)
}

function New-DebugRows {
    $rows = @()
    $rows += ,@('Debugging Issue', 'Debugging Steps', 'Tool Used', 'Final Result')
    foreach ($row in $debugRows) {
        $rows += ,@($row.Issue, $row.DebugSteps, $row.Tool, $row.Result)
    }
    return $rows
}

$bodyParts = @()
$bodyParts += New-Paragraph -Text 'Test Plan' -Style 'Title' -Center -Bold -Underline
$bodyParts += New-Paragraph -Text 'Project: Cozy Comfort Service-Oriented Computing Application'
$bodyParts += New-Paragraph -Text 'Testing scope: PHP customer site, seller/distributor/manufacturer dashboards, ASP.NET Core Web API, SQL Server database workflow, and automated service tests.'
$bodyParts += New-Table -Rows (New-TestPlanRows) -Widths @(700, 1300, 1900, 2600, 2200, 2600, 1000)
$bodyParts += New-Paragraph -PageBreak
$bodyParts += New-Paragraph -Text 'Test Cases' -Style 'Title' -Center -Bold -Underline

for ($i = 0; $i -lt $testCases.Count; $i++) {
    $bodyParts += New-Paragraph -Text ("Test Case {0}:" -f ($i + 1)) -Bold -Underline
    $bodyParts += New-DetailTable -Case $testCases[$i]
    $bodyParts += New-Paragraph
}

$bodyParts += New-Paragraph -PageBreak
$bodyParts += New-Paragraph -Text 'Debugging Process and Testing Results' -Style 'Title' -Center -Bold -Underline
$bodyParts += New-Paragraph -Text 'The following debugging activities were used while testing the developed application. Browser Developer Tools, API responses, PowerShell commands, and SQL Server Management Studio were used to identify and confirm issues.'
$bodyParts += New-Table -Rows (New-DebugRows) -Widths @(2200, 4200, 2200, 3200)
$bodyParts += New-Paragraph -Text 'Automated test result: All Cozy Comfort service tests passed.'

$documentXml = @"
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:body>
    $($bodyParts -join "`n    ")
    <w:sectPr>
      <w:pgSz w:w="11906" w:h="16838"/>
      <w:pgMar w:top="1134" w:right="1134" w:bottom="1134" w:left="1134" w:header="720" w:footer="720" w:gutter="0"/>
    </w:sectPr>
  </w:body>
</w:document>
"@

$stylesXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:styles xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:style w:type="paragraph" w:default="1" w:styleId="Normal">
    <w:name w:val="Normal"/>
    <w:pPr><w:spacing w:after="120"/></w:pPr>
    <w:rPr><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman"/><w:sz w:val="24"/><w:szCs w:val="24"/></w:rPr>
  </w:style>
  <w:style w:type="paragraph" w:styleId="Title">
    <w:name w:val="Title"/>
    <w:basedOn w:val="Normal"/>
    <w:pPr><w:spacing w:after="240"/></w:pPr>
    <w:rPr><w:rFonts w:ascii="Times New Roman" w:hAnsi="Times New Roman"/><w:b/><w:u w:val="single"/><w:sz w:val="32"/><w:szCs w:val="32"/></w:rPr>
  </w:style>
</w:styles>
'@

$contentTypesXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
  <Override PartName="/word/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml"/>
  <Override PartName="/docProps/core.xml" ContentType="application/vnd.openxmlformats-package.core-properties+xml"/>
  <Override PartName="/docProps/app.xml" ContentType="application/vnd.openxmlformats-officedocument.extended-properties+xml"/>
</Types>
'@

$rootRelsXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties" Target="docProps/core.xml"/>
  <Relationship Id="rId3" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties" Target="docProps/app.xml"/>
</Relationships>
'@

$documentRelsXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
</Relationships>
'@

$coreXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<cp:coreProperties xmlns:cp="http://schemas.openxmlformats.org/package/2006/metadata/core-properties" xmlns:dc="http://purl.org/dc/elements/1.1/" xmlns:dcterms="http://purl.org/dc/terms/" xmlns:dcmitype="http://purl.org/dc/dcmitype/" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
  <dc:title>Task 3 Test Plan and Test Cases</dc:title>
  <dc:subject>Cozy Comfort Testing</dc:subject>
  <dc:creator>Codex</dc:creator>
  <cp:lastModifiedBy>Codex</cp:lastModifiedBy>
</cp:coreProperties>
'@

$appXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Properties xmlns="http://schemas.openxmlformats.org/officeDocument/2006/extended-properties" xmlns:vt="http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes">
  <Application>Microsoft Word</Application>
</Properties>
'@

function Add-ZipEntry {
    param(
        [System.IO.Compression.ZipArchive]$Zip,
        [string]$EntryName,
        [string]$Content
    )

    $entry = $Zip.CreateEntry($EntryName)
    $stream = $entry.Open()
    try {
        $writer = [System.IO.StreamWriter]::new($stream, [System.Text.UTF8Encoding]::new($false))
        try {
            $writer.Write($Content)
        }
        finally {
            $writer.Dispose()
        }
    }
    finally {
        $stream.Dispose()
    }
}

[xml]$documentXml | Out-Null
[xml]$stylesXml | Out-Null
[xml]$contentTypesXml | Out-Null
[xml]$rootRelsXml | Out-Null
[xml]$documentRelsXml | Out-Null

if (Test-Path -LiteralPath $outPath) {
    [System.IO.File]::Delete($outPath)
}

$zip = [System.IO.Compression.ZipFile]::Open($outPath, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    Add-ZipEntry $zip '[Content_Types].xml' $contentTypesXml
    Add-ZipEntry $zip '_rels/.rels' $rootRelsXml
    Add-ZipEntry $zip 'docProps/core.xml' $coreXml
    Add-ZipEntry $zip 'docProps/app.xml' $appXml
    Add-ZipEntry $zip 'word/document.xml' $documentXml
    Add-ZipEntry $zip 'word/styles.xml' $stylesXml
    Add-ZipEntry $zip 'word/_rels/document.xml.rels' $documentRelsXml
}
finally {
    $zip.Dispose()
}

Write-Host "Created $outPath"
