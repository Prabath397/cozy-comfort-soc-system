$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$outPath = Join-Path $root 'docs\Task_4_Deployment_Techniques.docx'

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Escape-XmlText {
    param([string]$Text)
    return [System.Security.SecurityElement]::Escape($Text)
}

function New-Paragraph {
    param(
        [string]$Text,
        [string]$Style = 'Normal',
        [switch]$Bold
    )

    $escaped = Escape-XmlText $Text
    $effectiveStyle = if ([string]::IsNullOrWhiteSpace($Style)) { 'Normal' } else { $Style }
    $styleXml = if ($effectiveStyle -ne 'Normal') { "<w:pPr><w:pStyle w:val=`"$effectiveStyle`"/></w:pPr>" } else { '' }
    $boldXml = if ($Bold) { '<w:rPr><w:b/></w:rPr>' } else { '' }
    return "<w:p>$styleXml<w:r>$boldXml<w:t xml:space=`"preserve`">$escaped</w:t></w:r></w:p>"
}

function New-Bullet {
    param([string]$Text)

    $escaped = Escape-XmlText $Text
    return "<w:p><w:pPr><w:numPr><w:ilvl w:val=`"0`"/><w:numId w:val=`"1`"/></w:numPr></w:pPr><w:r><w:t xml:space=`"preserve`">$escaped</w:t></w:r></w:p>"
}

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

$paragraphs = @()
$paragraphs += New-Paragraph '4. Deployment Techniques Suitable for the Developed Application' 'Title'
$paragraphs += New-Paragraph 'The Cozy Comfort application can be deployed using several techniques because it contains three main parts: the PHP client/front end, the ASP.NET Core Web API, and the SQL Server database.'

$paragraphs += New-Paragraph '1. Single Server Deployment' 'Heading1'
$paragraphs += New-Paragraph 'For a small business or assignment demonstration, the most suitable method is single server deployment. The PHP client can be hosted using Apache/WAMP or IIS, the ASP.NET Core API can run on IIS or as a Windows service, and SQL Server Express can be installed on the same machine.'
$paragraphs += New-Paragraph 'This method is simple, low cost, and easy to manage. It is suitable for testing, demonstrations, and small-scale usage. The API URL can be configured in client/shared/config.php, while the database connection string is configured in appsettings.json.'

$paragraphs += New-Paragraph '2. Separate Server Deployment' 'Heading1'
$paragraphs += New-Paragraph 'For a more reliable production setup, the system can be split across different servers. The PHP client can run on a web server, the ASP.NET Core API can run on an application server, and SQL Server can run on a dedicated database server.'
$paragraphs += New-Paragraph 'This improves performance, security, and maintainability because each component is isolated. For example, the database server can be protected from direct public access, while only the API communicates with it.'

$paragraphs += New-Paragraph '3. Docker Deployment' 'Heading1'
$paragraphs += New-Paragraph 'Docker is suitable because the application has multiple services. The PHP client, .NET API, and SQL Server database can each be packaged into separate containers.'
$paragraphs += New-Paragraph 'A Docker-based deployment could include:' $null
$paragraphs += New-Bullet 'PHP client container'
$paragraphs += New-Bullet 'ASP.NET Core API container'
$paragraphs += New-Bullet 'SQL Server container'
$paragraphs += New-Paragraph 'Docker makes deployment more consistent because the same environment can be used on different machines. It also reduces issues caused by different software versions, such as PHP, .NET, or SQL Server configuration differences.'

$paragraphs += New-Paragraph '4. Docker Compose Deployment' 'Heading1'
$paragraphs += New-Paragraph 'Docker Compose is useful for running all application services together. A docker-compose.yml file can define the PHP client, API, and database as connected services.'
$paragraphs += New-Paragraph 'This is suitable for development, testing, and small production deployments because the whole system can be started with one command. It also makes the project easier to demonstrate and move between computers.'

$paragraphs += New-Paragraph '5. Kubernetes Deployment' 'Heading1'
$paragraphs += New-Paragraph 'Kubernetes is suitable for a larger production environment where the application needs high availability, scaling, and automatic recovery. The PHP client and ASP.NET Core API can be deployed as pods, while the database can be managed separately using a cloud database or persistent storage.'
$paragraphs += New-Paragraph 'Kubernetes can provide:' $null
$paragraphs += New-Bullet 'Automatic scaling'
$paragraphs += New-Bullet 'Load balancing'
$paragraphs += New-Bullet 'Restarting failed containers'
$paragraphs += New-Bullet 'Rolling updates'
$paragraphs += New-Bullet 'Centralized configuration using ConfigMaps and Secrets'
$paragraphs += New-Paragraph 'This approach is more complex, but it is suitable if the Cozy Comfort system grows and needs to support many customers, sellers, distributors, and manufacturers at the same time.'

$paragraphs += New-Paragraph '6. Cloud Deployment' 'Heading1'
$paragraphs += New-Paragraph 'The application can also be deployed to a cloud platform such as Azure, AWS, or Google Cloud. A suitable Azure deployment could use Azure App Service for the ASP.NET Core API, a web hosting service for the PHP client, and Azure SQL Database for data storage.'
$paragraphs += New-Paragraph 'Cloud deployment improves availability, backup, monitoring, and scalability. It also reduces the need to manage physical servers.'

$paragraphs += New-Paragraph 'Recommended Deployment Approach' 'Heading1'
$paragraphs += New-Paragraph 'For the current Cozy Comfort application, the most suitable deployment technique is single server deployment or Docker Compose deployment. These are simple, cost-effective, and appropriate for an academic project or small business prototype.'
$paragraphs += New-Paragraph 'For future production use, the best approach would be separate server deployment or cloud deployment, because they provide better security, scalability, and reliability. Kubernetes would only be necessary if the system becomes large and needs advanced scaling and automated container management.'

$documentXml = @"
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:body>
    $($paragraphs -join "`n    ")
    <w:sectPr>
      <w:pgSz w:w="11906" w:h="16838"/>
      <w:pgMar w:top="1440" w:right="1440" w:bottom="1440" w:left="1440" w:header="720" w:footer="720" w:gutter="0"/>
    </w:sectPr>
  </w:body>
</w:document>
"@

$stylesXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:styles xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:style w:type="paragraph" w:default="1" w:styleId="Normal">
    <w:name w:val="Normal"/>
    <w:rPr><w:sz w:val="22"/><w:szCs w:val="22"/></w:rPr>
  </w:style>
  <w:style w:type="paragraph" w:styleId="Title">
    <w:name w:val="Title"/>
    <w:basedOn w:val="Normal"/>
    <w:pPr><w:spacing w:after="240"/></w:pPr>
    <w:rPr><w:b/><w:sz w:val="32"/><w:szCs w:val="32"/></w:rPr>
  </w:style>
  <w:style w:type="paragraph" w:styleId="Heading1">
    <w:name w:val="heading 1"/>
    <w:basedOn w:val="Normal"/>
    <w:pPr><w:spacing w:before="240" w:after="120"/></w:pPr>
    <w:rPr><w:b/><w:sz w:val="26"/><w:szCs w:val="26"/></w:rPr>
  </w:style>
</w:styles>
'@

$numberingXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:numbering xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
  <w:abstractNum w:abstractNumId="0">
    <w:lvl w:ilvl="0">
      <w:start w:val="1"/>
      <w:numFmt w:val="bullet"/>
      <w:lvlText w:val="&#8226;"/>
      <w:lvlJc w:val="left"/>
      <w:pPr><w:ind w:left="720" w:hanging="360"/></w:pPr>
    </w:lvl>
  </w:abstractNum>
  <w:num w:numId="1"><w:abstractNumId w:val="0"/></w:num>
</w:numbering>
'@

$contentTypesXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
  <Override PartName="/word/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml"/>
  <Override PartName="/word/numbering.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.numbering+xml"/>
</Types>
'@

$rootRelsXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
</Relationships>
'@

$documentRelsXml = @'
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/numbering" Target="numbering.xml"/>
</Relationships>
'@

if (Test-Path -LiteralPath $outPath) {
    [System.IO.File]::Delete($outPath)
}

$zip = [System.IO.Compression.ZipFile]::Open($outPath, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    Add-ZipEntry $zip '[Content_Types].xml' $contentTypesXml
    Add-ZipEntry $zip '_rels/.rels' $rootRelsXml
    Add-ZipEntry $zip 'word/document.xml' $documentXml
    Add-ZipEntry $zip 'word/styles.xml' $stylesXml
    Add-ZipEntry $zip 'word/numbering.xml' $numberingXml
    Add-ZipEntry $zip 'word/_rels/document.xml.rels' $documentRelsXml
}
finally {
    $zip.Dispose()
}

Write-Host "Created $outPath"
