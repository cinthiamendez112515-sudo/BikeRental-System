using System.Text;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

const string BaseUrl = "https://localhost:7143"; 

string baseDir = AppContext.BaseDirectory;
string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
string capturasDir = Path.Combine(projectRoot, "Capturas");
string reportesDir = Path.Combine(projectRoot, "Reportes");
Directory.CreateDirectory(capturasDir);
Directory.CreateDirectory(reportesDir);

var resultados = new List<ResultadoPrueba>();

var options = new ChromeOptions();
options.AcceptInsecureCertificates = true;

using IWebDriver driver = new ChromeDriver(options);
driver.Manage().Window.Maximize();
var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

void Capturar(string nombreArchivo)
{
    var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
    screenshot.SaveAsFile(Path.Combine(capturasDir, $"{nombreArchivo}.png"));
}

string TextoSeguro(By selector)
{
    var elems = driver.FindElements(selector);
    return elems.Count > 0 ? elems[0].Text.Trim() : string.Empty;
}

void EjecutarEscenario(string hu, string escenario, Action prueba)
{
    try
    {
        prueba();
        string img = $"{hu}_{escenario}".Replace(" ", "_");
        Capturar(img);
        resultados.Add(new ResultadoPrueba(hu, escenario, "PASÓ", "Ejecución completada", $"{img}.png"));
    }
    catch (Exception ex)
    {
        string img = $"{hu}_{escenario}_ERROR".Replace(" ", "_");
        Capturar(img);
        resultados.Add(new ResultadoPrueba(hu, escenario, "FALLÓ", ex.Message, $"{img}.png"));
    }
}

void IrALogin()
{
    driver.Navigate().GoToUrl($"{BaseUrl}/login");
    wait.Until(d => d.FindElements(By.CssSelector("#username")).Count > 0);
}

// HU-01 - Escenario 1: Camino feliz
EjecutarEscenario("HU-01", "Camino_Feliz", () =>
{
    IrALogin();
    driver.FindElement(By.CssSelector("#username")).Clear();
    driver.FindElement(By.CssSelector("#username")).SendKeys("admin");
    driver.FindElement(By.CssSelector("#password")).Clear();
    driver.FindElement(By.CssSelector("#password")).SendKeys("Admin123!");
    driver.FindElement(By.CssSelector("#btn-login")).Click();

    wait.Until(d => d.Url.Contains("/bikes", StringComparison.OrdinalIgnoreCase) || !string.IsNullOrWhiteSpace(TextoSeguro(By.CssSelector("#login-message"))));
    if (!driver.Url.Contains("/bikes", StringComparison.OrdinalIgnoreCase))
        throw new Exception($"No redirigió a /bikes. URL actual: {driver.Url} | Mensaje: {TextoSeguro(By.CssSelector("#login-message"))}");
});

// HU-01 - Escenario 2: Prueba negativa (credenciales incorrectas)
EjecutarEscenario("HU-01", "Prueba_Negativa_Credenciales_Invalidas", () =>
{
    IrALogin();
    driver.FindElement(By.CssSelector("#username")).Clear();
    driver.FindElement(By.CssSelector("#username")).SendKeys("admin");
    driver.FindElement(By.CssSelector("#password")).Clear();
    driver.FindElement(By.CssSelector("#password")).SendKeys("ClaveMala999");
    driver.FindElement(By.CssSelector("#btn-login")).Click();

    wait.Until(d => !string.IsNullOrWhiteSpace(TextoSeguro(By.CssSelector("#login-message"))));
    if (driver.Url.Contains("/bikes", StringComparison.OrdinalIgnoreCase))
        throw new Exception("No debía redirigir a /bikes con contraseña inválida.");
});

// HU-01 - Escenario 3: Prueba de límites (longitud mínima < 3 caracteres)
EjecutarEscenario("HU-01", "Prueba_Limites_Longitud_Minima", () =>
{
    IrALogin();
    driver.FindElement(By.CssSelector("#username")).Clear();
    driver.FindElement(By.CssSelector("#username")).SendKeys("ab");
    driver.FindElement(By.CssSelector("#password")).Clear();
    driver.FindElement(By.CssSelector("#password")).SendKeys("12");
    driver.FindElement(By.CssSelector("#btn-login")).Click();

    wait.Until(d => !string.IsNullOrWhiteSpace(TextoSeguro(By.CssSelector("#login-message"))) || driver.FindElements(By.CssSelector(".validation-message")).Count > 0);
    if (driver.Url.Contains("/bikes", StringComparison.OrdinalIgnoreCase))
        throw new Exception("No debía permitir acceso con longitud menor al mínimo.");
});

void IrABikes()
{
    driver.Navigate().GoToUrl($"{BaseUrl}/bikes");
    wait.Until(d => d.FindElements(By.CssSelector("form button[type='submit']")).Count > 0);
}

// HU-02 - Escenario 1: Camino feliz (registrar y consultar bicicleta en el catálogo)
EjecutarEscenario("HU-02", "Camino_Feliz_Registro_Consulta", () =>
{
    IrABikes();
    var inputs = driver.FindElements(By.CssSelector("form input"));
    inputs[0].Clear();
    inputs[0].SendKeys("Giant");
    inputs[1].Clear();
    inputs[1].SendKeys("Talon 2");
    inputs[2].Clear();
    inputs[2].SendKeys("12");
    driver.FindElement(By.CssSelector("form button[type='submit']")).Click();

    wait.Until(d => d.PageSource.Contains("Giant") && d.PageSource.Contains("Talon 2"));
});

// HU-02 - Escenario 2: Prueba negativa (intentar guardar con marca vacía)
EjecutarEscenario("HU-02", "Prueba_Negativa_Campos_Vacios", () =>
{
    IrABikes();
    int filasAntes = driver.FindElements(By.CssSelector("table tbody tr")).Count;

    var inputs = driver.FindElements(By.CssSelector("form input"));
    inputs[0].Clear();
    inputs[1].Clear();
    inputs[1].SendKeys("ModeloSinMarca");
    inputs[2].Clear();
    inputs[2].SendKeys("10");
    driver.FindElement(By.CssSelector("form button[type='submit']")).Click();

    System.Threading.Thread.Sleep(1000);
    int filasDespues = driver.FindElements(By.CssSelector("table tbody tr")).Count;
    if (filasDespues > filasAntes || driver.PageSource.Contains("ModeloSinMarca"))
        throw new Exception("No debía registrar una bicicleta con la marca vacía.");
});

// HU-02 - Escenario 3: Prueba de límites (precio por hora en 0 / límite inferior)
EjecutarEscenario("HU-02", "Prueba_Limites_Precio_Cero", () =>
{
    IrABikes();
    var inputs = driver.FindElements(By.CssSelector("form input"));
    inputs[0].Clear();
    inputs[0].SendKeys("Specialized");
    inputs[1].Clear();
    inputs[1].SendKeys("Rockhopper");
    inputs[2].Clear();
    inputs[2].SendKeys("0");
    driver.FindElement(By.CssSelector("form button[type='submit']")).Click();

    System.Threading.Thread.Sleep(1000);
    // Verifica que la pantalla siga estable en /bikes y capture el estado tras el límite 0
    if (!driver.Url.Contains("/bikes", StringComparison.OrdinalIgnoreCase))
        throw new Exception($"Se salió de /bikes inesperadamente. URL actual: {driver.Url}");
});

void IrARentals()
{
    driver.Navigate().GoToUrl($"{BaseUrl}/rentals");
    wait.Until(d =>
    {
        var selects = d.FindElements(By.CssSelector("form select"));
        if (selects.Count < 2) return false;
        var bikeOpts = new SelectElement(selects[0]).Options;
        var custOpts = new SelectElement(selects[1]).Options;
        return bikeOpts.Any(o => o.GetAttribute("value") != "0") &&
               custOpts.Any(o => o.GetAttribute("value") != "0");
    });
}

// HU-03 - Escenario 1: Camino feliz
EjecutarEscenario("HU-03", "Camino_Feliz_Registro_Alquiler", () =>
{
    IrARentals();
    int filasAntes = driver.FindElements(By.CssSelector("table tbody tr")).Count;

    var selects = driver.FindElements(By.CssSelector("form select"));
    var bikeSelect = new SelectElement(selects[0]);
    var customerSelect = new SelectElement(selects[1]);

    var opcionBike = bikeSelect.Options.First(o => o.GetAttribute("value") != "0");
    var opcionCustomer = customerSelect.Options.First(o => o.GetAttribute("value") != "0");

    bikeSelect.SelectByValue(opcionBike.GetAttribute("value")!);
    customerSelect.SelectByValue(opcionCustomer.GetAttribute("value")!);
    driver.FindElement(By.CssSelector("form button[type='submit']")).Click();

    wait.Until(d =>
        d.FindElements(By.CssSelector("table tbody tr")).Count > filasAntes ||
        !string.IsNullOrWhiteSpace(TextoSeguro(By.CssSelector(".alert-danger"))));

    var alerta = TextoSeguro(By.CssSelector(".alert-danger"));
    if (!string.IsNullOrWhiteSpace(alerta))
        throw new Exception($"No se pudo registrar el alquiler: {alerta}");
});

// HU-03 - Escenario 2: Prueba negativa (sin seleccionar bicicleta ni cliente)
EjecutarEscenario("HU-03", "Prueba_Negativa_Sin_Seleccion", () =>
{
    IrARentals();
    int filasAntes = driver.FindElements(By.CssSelector("table tbody tr")).Count;

    var selects = driver.FindElements(By.CssSelector("form select"));
    new SelectElement(selects[0]).SelectByValue("0");
    new SelectElement(selects[1]).SelectByValue("0");
    driver.FindElement(By.CssSelector("form button[type='submit']")).Click();

    wait.Until(d => TextoSeguro(By.CssSelector(".alert-danger")).Contains("Debes seleccionar una bicicleta y un cliente válidos"));
    if (driver.FindElements(By.CssSelector("table tbody tr")).Count > filasAntes)
        throw new Exception("No debía agregarse un alquiler sin selección válida.");
});

// HU-03 - Escenario 3: Prueba de límites (selección incompleta)
EjecutarEscenario("HU-03", "Prueba_Limites_Seleccion_Incompleta", () =>
{
    IrARentals();
    int filasAntes = driver.FindElements(By.CssSelector("table tbody tr")).Count;

    var selects = driver.FindElements(By.CssSelector("form select"));
    var bikeSelect = new SelectElement(selects[0]);
    var opcionBike = bikeSelect.Options.First(o => o.GetAttribute("value") != "0");

    bikeSelect.SelectByValue(opcionBike.GetAttribute("value")!);
    new SelectElement(selects[1]).SelectByValue("0");
    driver.FindElement(By.CssSelector("form button[type='submit']")).Click();

    wait.Until(d => TextoSeguro(By.CssSelector(".alert-danger")).Contains("Debes seleccionar una bicicleta y un cliente válidos"));
    if (driver.FindElements(By.CssSelector("table tbody tr")).Count > filasAntes)
        throw new Exception("No debía agregarse un alquiler con selección incompleta.");
});

void IrACustomers()
{
    driver.Navigate().GoToUrl($"{BaseUrl}/customers");
    wait.Until(d =>
        d.FindElements(By.CssSelector("form input")).Count >= 3 &&
        d.FindElements(By.CssSelector("form button[type='submit']")).Count > 0);
}

// HU-04 - Escenario 1: Camino feliz (registrar y consultar cliente)
EjecutarEscenario("HU-04", "Camino_Feliz_Registro_Cliente", () =>
{
    IrACustomers();
    int filasAntes = driver.FindElements(By.CssSelector("table tbody tr")).Count;

    var inputs = driver.FindElements(By.CssSelector("form input"));
    inputs[0].Clear();
    inputs[0].SendKeys("Lucia");
    inputs[1].Clear();
    inputs[1].SendKeys("Gomez");
    inputs[2].Clear();
    inputs[2].SendKeys("lucia.gomez@test.com");
    driver.FindElement(By.CssSelector("form button[type='submit']")).Click();

    wait.Until(d =>
        d.FindElements(By.CssSelector("table tbody tr")).Count > filasAntes ||
        !string.IsNullOrWhiteSpace(TextoSeguro(By.CssSelector(".alert-danger"))));

    var alerta = TextoSeguro(By.CssSelector(".alert-danger"));
    if (!string.IsNullOrWhiteSpace(alerta))
        throw new Exception($"No se pudo registrar el cliente: {alerta}");
});

// HU-04 - Escenario 2: Prueba negativa (intentar guardar con nombre vacío)
EjecutarEscenario("HU-04", "Prueba_Negativa_Campos_Vacios", () =>
{
    IrACustomers();
    int filasAntes = driver.FindElements(By.CssSelector("table tbody tr")).Count;

    var inputs = driver.FindElements(By.CssSelector("form input"));
    inputs[0].Clear();
    inputs[1].Clear();
    inputs[1].SendKeys("ApellidoSinNombre");
    inputs[2].Clear();
    inputs[2].SendKeys("sin.nombre@test.com");
    driver.FindElement(By.CssSelector("form button[type='submit']")).Click();

    System.Threading.Thread.Sleep(1000);
    if (driver.FindElements(By.CssSelector("table tbody tr")).Count > filasAntes ||
        driver.PageSource.Contains("ApellidoSinNombre"))
        throw new Exception("No debía registrar un cliente con el nombre vacío.");
});

// HU-04 - Escenario 3: Prueba de límites (email con formato en el límite mínimo)
EjecutarEscenario("HU-04", "Prueba_Limites_Email_Minimo", () =>
{
    IrACustomers();
    int filasAntes = driver.FindElements(By.CssSelector("table tbody tr")).Count;

    var inputs = driver.FindElements(By.CssSelector("form input"));
    inputs[0].Clear();
    inputs[0].SendKeys("Ana");
    inputs[1].Clear();
    inputs[1].SendKeys("Ruiz");
    inputs[2].Clear();
    inputs[2].SendKeys("a@b.co");
    driver.FindElement(By.CssSelector("form button[type='submit']")).Click();

    wait.Until(d =>
        d.FindElements(By.CssSelector("table tbody tr")).Count > filasAntes ||
        !string.IsNullOrWhiteSpace(TextoSeguro(By.CssSelector(".alert-danger"))));

    if (!driver.Url.Contains("/customers", StringComparison.OrdinalIgnoreCase))
        throw new Exception($"Se salió de /customers inesperadamente. URL actual: {driver.Url}");
});

// HU-05 - Escenario 1: Camino feliz (devolver un alquiler activo en /rentals)
EjecutarEscenario("HU-05", "Camino_Feliz_Devolver_Alquiler", () =>
{
    driver.Navigate().GoToUrl($"{BaseUrl}/rentals");
    wait.Until(d => d.FindElements(By.CssSelector("table tbody tr")).Count > 0);

    var botonesDevolver = driver.FindElements(By.XPath("//table//tbody//tr//button[contains(., 'Devolver')]"));
    if (botonesDevolver.Count > 0)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'}); arguments[0].click();", botonesDevolver[0]);
        System.Threading.Thread.Sleep(1500);
    }

    var alerta = TextoSeguro(By.CssSelector(".alert-danger"));
    if (!string.IsNullOrWhiteSpace(alerta))
        throw new Exception($"Error al devolver alquiler: {alerta}");
});

// HU-05 - Escenario 2: Prueba negativa (verificar que no queden alquileres activos pendientes de devolver)
EjecutarEscenario("HU-05", "Prueba_Negativa_Sin_Alquiler_Activo", () =>
{
    driver.Navigate().GoToUrl($"{BaseUrl}/rentals");
    wait.Until(d => d.FindElements(By.CssSelector("table tbody tr")).Count > 0);

    var botonesDevolver = driver.FindElements(By.CssSelector("table tbody tr button.btn-outline-success"));
    if (botonesDevolver.Count > 0)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'}); arguments[0].click();", botonesDevolver[0]);
        System.Threading.Thread.Sleep(1500);
        driver.Navigate().GoToUrl($"{BaseUrl}/rentals");
        wait.Until(d => d.FindElements(By.CssSelector("table tbody tr")).Count > 0);
    }

    var restantes = driver.FindElements(By.CssSelector("table tbody tr button.btn-outline-success"));
    if (restantes.Count > 0)
        throw new Exception("Aún existen alquileres activos con botón 'Devolver'.");
});

// HU-05 - Escenario 3: Prueba de límites (eliminar un registro de alquiler y confirmar alerta JS)
EjecutarEscenario("HU-05", "Prueba_Limites_Eliminar_Alquiler", () =>
{
    driver.Navigate().GoToUrl($"{BaseUrl}/rentals");
    wait.Until(d => d.FindElements(By.CssSelector("table tbody tr")).Count > 0);

    int filasAntes = driver.FindElements(By.CssSelector("table tbody tr")).Count;
    var botonesEliminar = driver.FindElements(By.XPath("//table//tbody//tr//button[contains(., 'Eliminar')]"));
    if (botonesEliminar.Count == 0)
        throw new Exception("No hay registros de alquiler para probar la eliminación.");

    var ultimoBoton = botonesEliminar[botonesEliminar.Count - 1];
    ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center'}); arguments[0].click();", ultimoBoton);

    try
    {
        var alertaJs = wait.Until(d => d.SwitchTo().Alert());
        alertaJs.Accept();
    }
    catch (WebDriverTimeoutException)
    {
        // Si no aparece diálogo nativo, continuamos validando la tabla
    }

    System.Threading.Thread.Sleep(1500);
    int filasDespues = driver.FindElements(By.CssSelector("table tbody tr")).Count;
    if (filasDespues > filasAntes)
        throw new Exception("No debía aumentar la cantidad de filas al intentar eliminar un alquiler.");
});
var html = new StringBuilder();
html.Append("<!DOCTYPE html><html lang='es'><head><meta charset='utf-8'><title>Reporte Selenium - BikeRental</title>");
html.Append("<style>body{font-family:Arial,sans-serif;margin:24px}table{border-collapse:collapse;width:100%}th,td{border:1px solid #ccc;padding:8px;text-align:left}th{background:#f2f2f2}.ok{color:#155724;background:#d4edda;font-weight:bold}.fail{color:#721c24;background:#f8d7da;font-weight:bold}</style></head><body>");
html.Append("<h1>Reporte de Pruebas Automatizadas - BikeRental (HU-01 a HU-05)</h1>");
html.Append($"<p>Fecha de ejecución: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>");
html.Append("<table><thead><tr><th>HU</th><th>Escenario</th><th>Estado</th><th>Detalle</th><th>Captura</th></tr></thead><tbody>");

foreach (var r in resultados)
{
    string claseEstado = r.Estado.Equals("PASÓ", StringComparison.OrdinalIgnoreCase) || r.Estado.Equals("PASS", StringComparison.OrdinalIgnoreCase)
        ? "ok"
        : "fail";

    string capturaHtml = string.IsNullOrWhiteSpace(r.Captura)
        ? "-"
        : $"<a href='../Capturas/{System.Net.WebUtility.HtmlEncode(r.Captura)}'>{System.Net.WebUtility.HtmlEncode(r.Captura)}</a>";

    html.Append("<tr>");
    html.Append($"<td>{System.Net.WebUtility.HtmlEncode(r.Hu)}</td>");
    html.Append($"<td>{System.Net.WebUtility.HtmlEncode(r.Escenario)}</td>");
    html.Append($"<td class='{claseEstado}'>{System.Net.WebUtility.HtmlEncode(r.Estado)}</td>");
    html.Append($"<td>{System.Net.WebUtility.HtmlEncode(r.Detalle)}</td>");
    html.Append($"<td>{capturaHtml}</td>");
    html.Append("</tr>");
}

html.Append("</tbody></table></body></html>");

string reportePath = Path.Combine(reportesDir, "ReportePruebas.html");
File.WriteAllText(reportePath, html.ToString(), Encoding.UTF8);
Console.WriteLine($"Reporte generado en: {reportePath}");

record ResultadoPrueba(string Hu, string Escenario, string Estado, string Detalle, string Captura);