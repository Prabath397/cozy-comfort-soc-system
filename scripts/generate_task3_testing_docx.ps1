$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$outPath = Join-Path $root 'docs\Task_3_Test_Plan_and_Test_Cases.docx'

$testCases = @(
    [pscustomobject]@{
        Id='TC01'; Name='Build Solution Successfully'; Steps='Run dotnet build CozyComfort.sln from the project folder.'; Data='CozyComfort.sln'; Expected='Build completed with 0 errors.'; Actual='Build completed successfully during development validation.'; Result='Pass'; Evidence='PowerShell build output showing Build succeeded.'
    },
    [pscustomobject]@{
        Id='TC02'; Name='Apply Database Migration'; Steps='Run the Entity Framework database update command for CozyComfortDbContext.'; Data='SQL Server Express database CozyComfortDb'; Expected='Database and required tables are created or updated.'; Actual='Database migration completed and application tables were available.'; Result='Pass'; Evidence='SSMS table list or migration command output.'
    },
    [pscustomobject]@{
        Id='TC03'; Name='API Documentation Page Loads'; Steps='Start the API and open http://localhost:5088/api/docs.'; Data='Browser request to API docs URL'; Expected='Scalar API documentation page loads.'; Actual='API documentation page loaded successfully.'; Result='Pass'; Evidence='Screenshot of Scalar API documentation page.'
    },
    [pscustomobject]@{
        Id='TC04'; Name='OpenAPI JSON Loads'; Steps='Send GET request to http://localhost:5088/openapi/v1.json.'; Data='OpenAPI endpoint'; Expected='OpenAPI JSON document is returned.'; Actual='OpenAPI JSON response returned successfully.'; Result='Pass'; Evidence='PowerShell Invoke-RestMethod output or browser JSON response.'
    },
    [pscustomobject]@{
        Id='TC05'; Name='View Product List API'; Steps='Send GET request to /api/products.'; Data='Product list request'; Expected='All blanket models are returned.'; Actual='Product records were returned for the customer product page.'; Result='Pass'; Evidence='API response containing blanket product details.'
    },
    [pscustomobject]@{
        Id='TC06'; Name='View Single Product With Valid ID'; Steps='Send GET request to /api/products/1.'; Data='Valid product ID: 1'; Expected='Selected product details are returned.'; Actual='Product details returned successfully.'; Result='Pass'; Evidence='API response showing product id, name, price, and description.'
    },
    [pscustomobject]@{
        Id='TC07'; Name='View Single Product With Invalid ID'; Steps='Send GET request to /api/products/999.'; Data='Invalid product ID: 999'; Expected='API returns Not Found response.'; Actual='Invalid product ID was not returned as a valid product.'; Result='Pass'; Evidence='API response/status showing product not found.'
    },
    [pscustomobject]@{
        Id='TC08'; Name='Seller Login With Valid Credentials'; Steps='Open seller login page and enter valid seller credentials.'; Data='Username: seller, Password: seller123'; Expected='Seller dashboard opens.'; Actual='Seller logged in and dashboard was displayed.'; Result='Pass'; Evidence='Screenshot of seller dashboard after login.'
    },
    [pscustomobject]@{
        Id='TC09'; Name='Login With Invalid Credentials'; Steps='Open dashboard login page and enter incorrect username or password.'; Data='Incorrect username/password'; Expected='Login fails and error message is shown.'; Actual='Invalid login was rejected.'; Result='Pass'; Evidence='Screenshot of invalid login message.'
    },
    [pscustomobject]@{
        Id='TC10'; Name='Distributor Login With Valid Credentials'; Steps='Open distributor login page and enter valid distributor credentials.'; Data='Username: distributor, Password: distributor123'; Expected='Distributor dashboard opens.'; Actual='Distributor dashboard opened successfully.'; Result='Pass'; Evidence='Screenshot of distributor dashboard.'
    },
    [pscustomobject]@{
        Id='TC11'; Name='Manufacturer Login With Valid Credentials'; Steps='Open manufacturer login page and enter valid manufacturer credentials.'; Data='Username: manufacturer, Password: manufacturer123'; Expected='Manufacturer dashboard opens.'; Actual='Manufacturer dashboard opened successfully.'; Result='Pass'; Evidence='Screenshot of manufacturer dashboard.'
    },
    [pscustomobject]@{
        Id='TC12'; Name='Customer Product Page Loads'; Steps='Open http://localhost:8080/customer-site/products.php.'; Data='Customer product page URL'; Expected='Products are displayed from the API.'; Actual='Customer product page displayed available blanket products.'; Result='Pass'; Evidence='Screenshot of customer products page.'
    },
    [pscustomobject]@{
        Id='TC13'; Name='Add Product To Cart'; Steps='Click Add to cart for a blanket product on the products page.'; Data='Selected blanket product'; Expected='Product is added to shopping cart.'; Actual='Selected product was added to cart.'; Result='Pass'; Evidence='Screenshot of cart containing selected product.'
    },
    [pscustomobject]@{
        Id='TC14'; Name='Update Cart Quantity'; Steps='Open cart and use plus/minus quantity controls.'; Data='Quantity changed from 1 to 2'; Expected='Cart quantity and total amount update correctly.'; Actual='Cart quantity and calculated total updated correctly.'; Result='Pass'; Evidence='Screenshot of updated cart quantity and total.'
    },
    [pscustomobject]@{
        Id='TC15'; Name='Checkout Order With Seller Stock'; Steps='Add CloudWeave Classic to cart, keep quantity within seller stock, enter customer details, and submit order.'; Data='Customer name, email, product id 1, quantity 1'; Expected='Order is confirmed immediately.'; Actual='Order status became Confirmed because seller stock was available.'; Result='Pass'; Evidence='Checkout success message and seller dashboard order status.'
    },
    [pscustomobject]@{
        Id='TC16'; Name='Seller Dashboard Shows Customer Order'; Steps='Login as seller after placing a customer order and view customer orders.'; Data='Confirmed customer order'; Expected='New order appears in seller dashboard.'; Actual='Seller dashboard displayed the created customer order.'; Result='Pass'; Evidence='Screenshot of seller dashboard customer orders table.'
    },
    [pscustomobject]@{
        Id='TC17'; Name='Checkout With Insufficient Seller Stock'; Steps='Place an order with quantity greater than seller stock.'; Data='Product quantity higher than seller inventory'; Expected='Order status becomes WaitingForDistributor and distributor request is created.'; Actual='Order waited for distributor and service request was created.'; Result='Pass'; Evidence='Seller dashboard order status and distributor request table.'
    },
    [pscustomobject]@{
        Id='TC18'; Name='Distributor Dashboard Receives Pending Request'; Steps='Login as distributor after insufficient seller stock order.'; Data='Pending seller-to-distributor request'; Expected='Pending request appears in distributor dashboard.'; Actual='Distributor dashboard displayed pending request.'; Result='Pass'; Evidence='Screenshot of distributor pending requests.'
    },
    [pscustomobject]@{
        Id='TC19'; Name='Distributor Approves Stock Request'; Steps='Click Approve on a pending distributor request.'; Data='Distributor stock available'; Expected='Request is approved and linked customer order is confirmed.'; Actual='Request was approved and order status updated to Confirmed.'; Result='Pass'; Evidence='Distributor request status and seller order status.'
    },
    [pscustomobject]@{
        Id='TC20'; Name='Seller Receives Notification After Distributor Approval'; Steps='Approve distributor request and return to seller dashboard notifications.'; Data='Approved distributor request'; Expected='Seller receives workflow notification.'; Actual='Seller notification was shown after distributor approval.'; Result='Pass'; Evidence='Screenshot of seller notification list.'
    },
    [pscustomobject]@{
        Id='TC21'; Name='Distributor Escalates Request To Manufacturer'; Steps='Set distributor stock low or zero, place large order, then approve as distributor.'; Data='Distributor inventory insufficient'; Expected='Distributor request becomes Escalated and manufacturer request is created.'; Actual='Request was escalated to manufacturer when distributor stock was insufficient.'; Result='Pass'; Evidence='Distributor request status and manufacturer dashboard request.'
    },
    [pscustomobject]@{
        Id='TC22'; Name='Manufacturer Dashboard Receives Escalated Request'; Steps='Login as manufacturer after distributor escalation.'; Data='Escalated manufacturer request'; Expected='Manufacturer dashboard shows the escalated request.'; Actual='Manufacturer dashboard displayed the escalated request.'; Result='Pass'; Evidence='Screenshot of manufacturer request table.'
    },
    [pscustomobject]@{
        Id='TC23'; Name='Manufacturer Approves Request With Factory Stock'; Steps='Click Approve on manufacturer request when factory stock is available.'; Data='Manufacturer stock available'; Expected='Request is approved and customer order is confirmed.'; Actual='Manufacturer approval confirmed the linked customer order.'; Result='Pass'; Evidence='Manufacturer request status and seller order status.'
    },
    [pscustomobject]@{
        Id='TC24'; Name='Manufacturer Provides Lead Time When Stock Is Insufficient'; Steps='Set manufacturer stock below requested quantity and approve manufacturer request.'; Data='Factory stock insufficient, production capacity available'; Expected='Order becomes ConfirmedWithLeadTime.'; Actual='API returned lead-time based fulfillment decision.'; Result='Pass'; Evidence='Order status showing ConfirmedWithLeadTime.'
    },
    [pscustomobject]@{
        Id='TC25'; Name='Reject Distributor Request'; Steps='Create or select a pending distributor request and click Reject.'; Data='Pending distributor request'; Expected='Request status becomes Rejected and linked order becomes Rejected.'; Actual='Request was rejected and linked order was updated.'; Result='Pass'; Evidence='Dashboard status or API response showing Rejected.'
    },
    [pscustomobject]@{
        Id='TC26'; Name='Create Manual Seller To Distributor Request'; Steps='Login as seller, create distributor request, choose product and quantity, then submit.'; Data='Product id 1, quantity 10, request notes'; Expected='Manual request is sent to distributor.'; Actual='Manual seller request appeared in distributor dashboard.'; Result='Pass'; Evidence='Seller request form and distributor request table.'
    },
    [pscustomobject]@{
        Id='TC27'; Name='Create Manual Distributor To Manufacturer Request'; Steps='Login as distributor, create manufacturer request, choose product and quantity, then submit.'; Data='Product id 1, quantity 50, request notes'; Expected='Manual request is sent to manufacturer.'; Actual='Manual distributor request appeared in manufacturer dashboard.'; Result='Pass'; Evidence='Distributor request form and manufacturer dashboard.'
    },
    [pscustomobject]@{
        Id='TC28'; Name='Update Inventory Quantity'; Steps='Open an admin dashboard inventory section and update stock quantity.'; Data='Owner type, product id, new quantity'; Expected='Inventory quantity is saved and displayed correctly.'; Actual='Inventory update was saved and returned by API.'; Result='Pass'; Evidence='Dashboard inventory table or /api/inventory response.'
    },
    [pscustomobject]@{
        Id='TC29'; Name='Mark Notification As Read'; Steps='Open dashboard notifications and mark a notification as read.'; Data='Unread notification ID'; Expected='Notification is marked as read.'; Actual='Notification read status was updated.'; Result='Pass'; Evidence='Notification list or API response 204 No Content.'
    },
    [pscustomobject]@{
        Id='TC30'; Name='Run Automated Service Tests'; Steps='Run dotnet run --project tests\CozyComfort.Tests\CozyComfort.Tests.csproj.'; Data='In-memory test data store'; Expected='All automated service tests pass.'; Actual='All Cozy Comfort service tests passed.'; Result='Pass'; Evidence='PowerShell output: All Cozy Comfort service tests passed.'
    }
)

$debugRows = @(
    [pscustomobject]@{ Issue='API not responding in browser'; DebugSteps='Checked API terminal, confirmed API was not running, started API using dotnet run --project src\CozyComfort.Api\CozyComfort.Api.csproj --urls http://localhost:5088.'; Tool='PowerShell and browser'; Result='API started and /api/docs loaded successfully.' },
    [pscustomobject]@{ Issue='PHP client cannot call API'; DebugSteps='Checked browser Developer Tools Network tab and verified client/shared/config.php API base URL.'; Tool='Browser DevTools and config.php'; Result='API base URL confirmed as http://localhost:5088/api.' },
    [pscustomobject]@{ Issue='Database tables missing'; DebugSteps='Ran Entity Framework migration command and checked CozyComfortDb tables in SQL Server Management Studio.'; Tool='dotnet ef and SSMS'; Result='Required tables were created and seeded data was available.' },
    [pscustomobject]@{ Issue='Order not appearing in seller dashboard'; DebugSteps='Checked /api/orders response and verified order creation API result before refreshing seller dashboard.'; Tool='Invoke-RestMethod and seller dashboard'; Result='Order appeared after successful API response and dashboard refresh.' },
    [pscustomobject]@{ Issue='Build file locked by running API'; DebugSteps='Identified running dotnet process, stopped only the API process, then rebuilt solution.'; Tool='PowerShell process list and dotnet build'; Result='Build completed successfully after process was stopped.' }
)

if ($env:COZY_TASK3_DATA_ONLY -eq '1') {
    return
}

function Set-CellText {
    param($Table, [int]$Row, [int]$Column, [string]$Text, [switch]$Bold)
    $cell = $Table.Cell($Row, $Column)
    $cell.Range.Text = $Text
    $cell.Range.Font.Bold = [int]$Bold.IsPresent
    $cell.Range.Font.Name = 'Times New Roman'
    $cell.Range.Font.Size = 12
    $cell.VerticalAlignment = 1
}

function Add-CenteredHeading {
    param($Selection, [string]$Text, [int]$Size = 16)
    $Selection.ParagraphFormat.Alignment = 1
    $Selection.Font.Name = 'Times New Roman'
    $Selection.Font.Size = $Size
    $Selection.Font.Bold = 1
    $Selection.Font.Underline = 1
    $Selection.TypeText($Text)
    $Selection.TypeParagraph()
    $Selection.Font.Bold = 0
    $Selection.Font.Underline = 0
    $Selection.ParagraphFormat.Alignment = 0
}

function Add-BodyParagraph {
    param($Selection, [string]$Text)
    $Selection.Font.Name = 'Times New Roman'
    $Selection.Font.Size = 12
    $Selection.Font.Bold = 0
    $Selection.Font.Underline = 0
    $Selection.ParagraphFormat.Alignment = 0
    $Selection.TypeText($Text)
    $Selection.TypeParagraph()
}

function Add-TestPlanTable {
    param($Document, $Selection, $Cases)

    $headers = @('No', 'Test Case Id', 'Test Case Name', 'Test Steps', 'Test Data', 'Expected Results', 'Test Result')
    $table = $Document.Tables.Add($Selection.Range, $Cases.Count + 1, $headers.Count)
    $table.Borders.Enable = 1

    for ($c = 1; $c -le $headers.Count; $c++) {
        Set-CellText $table 1 $c $headers[$c - 1] -Bold
    }

    for ($i = 0; $i -lt $Cases.Count; $i++) {
        $case = $Cases[$i]
        $row = $i + 2
        Set-CellText $table $row 1 ([string]($i + 1))
        Set-CellText $table $row 2 $case.Id
        Set-CellText $table $row 3 $case.Name
        Set-CellText $table $row 4 $case.Steps
        Set-CellText $table $row 5 $case.Data
        Set-CellText $table $row 6 $case.Expected
        Set-CellText $table $row 7 $case.Result
    }

    $table.AutoFitBehavior(2)
    $Selection.SetRange($table.Range.End, $table.Range.End)
    $Selection.TypeParagraph()
}

function Add-TestCaseDetail {
    param($Document, $Selection, $Case, [int]$Number)

    $Selection.Font.Name = 'Times New Roman'
    $Selection.Font.Size = 12
    $Selection.Font.Bold = 1
    $Selection.Font.Underline = 1
    $Selection.TypeText("Test Case $Number" + ':')
    $Selection.TypeParagraph()
    $Selection.Font.Bold = 0
    $Selection.Font.Underline = 0

    $table = $Document.Tables.Add($Selection.Range, 7, 2)
    $table.Borders.Enable = 1
    $labels = @('Test Case ID', 'Test Objectives', 'Test Data', 'Expected Results', 'Actual results', 'Conclusion', 'Screenshot')
    $values = @($Case.Id, $Case.Name, $Case.Data, $Case.Expected, $Case.Actual, $Case.Result, $Case.Evidence)

    for ($r = 1; $r -le 7; $r++) {
        Set-CellText $table $r 1 $labels[$r - 1]
        Set-CellText $table $r 2 $values[$r - 1]
    }

    $table.AutoFitBehavior(2)
    $Selection.SetRange($table.Range.End, $table.Range.End)
    $Selection.TypeParagraph()
}

function Add-DebuggingTable {
    param($Document, $Selection, $Rows)

    $headers = @('Debugging Issue', 'Debugging Steps', 'Tool Used', 'Final Result')
    $table = $Document.Tables.Add($Selection.Range, $Rows.Count + 1, $headers.Count)
    $table.Borders.Enable = 1

    for ($c = 1; $c -le $headers.Count; $c++) {
        Set-CellText $table 1 $c $headers[$c - 1] -Bold
    }

    for ($i = 0; $i -lt $Rows.Count; $i++) {
        $row = $i + 2
        Set-CellText $table $row 1 $Rows[$i].Issue
        Set-CellText $table $row 2 $Rows[$i].DebugSteps
        Set-CellText $table $row 3 $Rows[$i].Tool
        Set-CellText $table $row 4 $Rows[$i].Result
    }

    $table.AutoFitBehavior(2)
    $Selection.SetRange($table.Range.End, $table.Range.End)
    $Selection.TypeParagraph()
}

$word = $null
$document = $null
try {
    $word = New-Object -ComObject Word.Application
    $word.Visible = $false
    $word.ScreenUpdating = $false
    $document = $word.Documents.Add()
    $selection = $word.Selection

    $document.PageSetup.TopMargin = $word.CentimetersToPoints(2)
    $document.PageSetup.BottomMargin = $word.CentimetersToPoints(2)
    $document.PageSetup.LeftMargin = $word.CentimetersToPoints(2)
    $document.PageSetup.RightMargin = $word.CentimetersToPoints(2)

    Add-CenteredHeading $selection 'Test Plan' 16
    Add-BodyParagraph $selection 'Project: Cozy Comfort Service-Oriented Computing Application'
    Add-BodyParagraph $selection 'Testing scope: PHP customer site, seller/distributor/manufacturer dashboards, ASP.NET Core Web API, SQL Server database workflow, and automated service tests.'
    Add-TestPlanTable $document $selection $testCases

    $selection.InsertBreak(7)
    Add-CenteredHeading $selection 'Test Cases' 16
    for ($i = 0; $i -lt $testCases.Count; $i++) {
        Add-TestCaseDetail $document $selection $testCases[$i] ($i + 1)
    }

    $selection.InsertBreak(7)
    Add-CenteredHeading $selection 'Debugging Process and Testing Results' 16
    Add-BodyParagraph $selection 'The following debugging activities were used while testing the developed application. Browser Developer Tools, API responses, PowerShell commands, and SQL Server Management Studio were used to identify and confirm issues.'
    Add-DebuggingTable $document $selection $debugRows
    Add-BodyParagraph $selection 'Automated test result: All Cozy Comfort service tests passed.'

    if (Test-Path -LiteralPath $outPath) {
        Remove-Item -LiteralPath $outPath -Force
    }
    $document.SaveAs2($outPath, 16)
    Write-Host "Created $outPath"
}
finally {
    if ($document -ne $null) {
        $document.Close([ref]$false)
    }
    if ($word -ne $null) {
        $word.Quit()
    }
}
