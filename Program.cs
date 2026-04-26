using CampusRouteLab.Middleware;
using CampusRouteLab.Services;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);

// Добавляем Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Регистрация сервисов
builder.Services.AddCampusServices();

var app = builder.Build();

// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Custom middleware
app.UseRequestAudit();

// ===== БИЗНЕС-МАРШРУТЫ =====

// GET / - стартовая страница
app.MapGet("/", () => Results.Text(@"
    <!DOCTYPE html>
    <html>
    <head><meta charset=""UTF-8""><title>CampusRouteLab</title></head>
    <body>
        <h1>CampusRouteLab</h1>
        <p>Учебный диагностический веб-сервис кафедры</p>
        <h2>Бизнес-маршруты:</h2>
        <ul>
            <li><a href=""/students"">/students</a> - список групп</li>
            <li><a href=""/students/PI-101"">/students/PI-101</a> - группа PI-101</li>
            <li><a href=""/students/PI-101/1"">/students/PI-101/1</a> - студент ID=1</li>
            <li><a href=""/students/XXX/1"">/students/XXX/1</a> - 404 тест</li>
            <li><a href=""/reports"">/reports</a> - отчёт (без параметра)</li>
            <li><a href=""/reports/detailed"">/reports/detailed</a> - отчёт с параметром</li>
            <li><a href=""/portal"">/portal</a> - значения по умолчанию</li>
            <li><a href=""/portal/news/main"">/portal/news/main</a> - с параметрами</li>
            <li><a href=""/portal/news/main/42"">/portal/news/main/42</a> - с id</li>
            <li><a href=""/files/folder/subfolder/file.txt"">/files/folder/subfolder/file.txt</a> - catch-all</li>
        </ul>
        <h2>Диагностические маршруты:</h2>
        <ul>
            <li><a href=""/routes"">/routes</a> - все endpoints</li>
            <li><a href=""/diag/lifetimes"">/diag/lifetimes</a> - жизненные циклы</li>
            <li><a href=""/diag/lifetimes/check"">/diag/lifetimes/check</a> - проверка transient</li>
            <li><a href=""/diag/request-services"">/diag/request-services</a> - через RequestServices</li>
            <li><a href=""/diag/app-services"">/diag/app-services</a> - через app.Services</li>
        </ul>
        <h2>Заголовки middleware:</h2>
        <p>Откройте DevTools (F12) -> Network -> Выберите любой запрос -> Headers</p>
        <p>Вы увидите: <strong>X-App-Instance</strong>, <strong>X-Request-Id</strong>, <strong>X-Transient-Id</strong></p>
    </body>
    </html>
", "text/html; charset=utf-8"));

// GET /students - список групп
app.MapGet("/students", (IStudentCatalogService catalog) =>
{
    var groups = catalog.GetGroups();
    var result = groups.Select(g => new
    {
        group = g,
        studentCount = catalog.GetGroupInfo(g)?.StudentCount ?? 0
    });
    return Results.Ok(result);
});

// GET /students/{group} - информация о группе
app.MapGet("/students/{group}", (string group, IStudentCatalogService catalog) =>
{
    var groupInfo = catalog.GetGroupInfo(group);
    if (groupInfo == null)
        return Results.NotFound($"Группа {group} не найдена");

    return Results.Ok(new
    {
        groupInfo.GroupName,
        groupInfo.StudentCount,
        students = groupInfo.Students
    });
});

// GET /students/{group}/{id} - студент по ID
app.MapGet("/students/{group}/{id}", (string group, int id, IStudentCatalogService catalog) =>
{
    var student = catalog.GetStudent(group, id);
    if (student == null)
        return Results.NotFound($"Студент с ID {id} в группе {group} не найден");

    return Results.Ok(student);
});

// GET /reports/{section?} - необязательный параметр
app.MapGet("/reports/{section?}", (string? section) =>
{
    var sectionName = section ?? "overview";
    return Results.Ok(new
    {
        section = sectionName,
        message = $"Отчёт по разделу: {sectionName}",
        timestamp = DateTime.Now
    });
});

// GET /portal/{module=home}/{page=index}/{id?} - значения по умолчанию
app.MapGet("/portal/{module=home}/{page=index}/{id?}", (string module, string page, string? id) =>
{
    return Results.Ok(new
    {
        module,
        page,
        id = id ?? "не указан",
        message = $"Модуль: {module}, Страница: {page}, ID: {id ?? "не указан"}"
    });
});

// GET /files/{**path} - catch-all маршрут
app.MapGet("/files/{**path}", (string path) =>
{
    return Results.Ok(new
    {
        originalPath = path,
        message = $"Запрошен путь: /files/{path}",
        timestamp = DateTime.Now
    });
});

// ===== ДИАГНОСТИЧЕСКИЕ МАРШРУТЫ =====

// GET /routes - все зарегистрированные endpoint-ы
app.MapGet("/routes", (EndpointDataSource endpointDataSource) =>
{
    var routes = endpointDataSource.Endpoints
        .OfType<RouteEndpoint>()
        .Select(e => new
        {
            pattern = e.RoutePattern.RawText,
            methods = e.Metadata?.GetMetadata<HttpMethodMetadata>()?.HttpMethods ?? new List<string>()
        });
    return Results.Ok(routes);
});

// GET /diag/lifetimes - демонстрация жизненных циклов
app.MapGet("/diag/lifetimes", (
    IAppInfoService appInfo,
    IRequestContextService requestContext,
    ITransientMarkerService transientMarker,
    DiagnosticsReportService reportService) =>
{
    return Results.Ok(new
    {
        direct = new
        {
            singleton = new { appInfo.AppInstanceId, appInfo.StartedAt },
            scoped = new { requestContext.RequestId, requestContext.CreatedAt },
            transient = new { transientMarker.MarkerId }
        },
        fromReportService = reportService.GetReport()
    });
});

// GET /diag/lifetimes/check - проверка transient (должны отличаться)
app.MapGet("/diag/lifetimes/check", (
    ITransientMarkerService transient1,
    ITransientMarkerService transient2,
    ITransientMarkerService transient3) =>
{
    return Results.Ok(new
    {
        firstTransient = transient1.MarkerId,
        secondTransient = transient2.MarkerId,
        thirdTransient = transient3.MarkerId,
        allDifferent = transient1.MarkerId != transient2.MarkerId &&
                       transient2.MarkerId != transient3.MarkerId &&
                       transient1.MarkerId != transient3.MarkerId,
        explanation = "Transient-сервисы создают новый экземпляр при каждом запросе"
    });
});

// GET /diag/request-services - получение зависимости через RequestServices
app.MapGet("/diag/request-services", (HttpContext context) =>
{
    var requestContext = context.RequestServices.GetRequiredService<IRequestContextService>();
    return Results.Ok(new
    {
        requestId = requestContext.RequestId,
        createdAt = requestContext.CreatedAt,
        message = "Зависимость получена через HttpContext.RequestServices"
    });
});

// GET /diag/app-services - получение singleton-сервиса через app.Services
app.MapGet("/diag/app-services", (IServiceProvider services) =>
{
    var appInfo = services.GetRequiredService<IAppInfoService>();
    return Results.Ok(new
    {
        appInstanceId = appInfo.AppInstanceId,
        startedAt = appInfo.StartedAt,
        message = "Зависимость получена через app.Services (только для singleton)"
    });
});

app.Run();