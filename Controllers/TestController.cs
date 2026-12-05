using System;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorDeTarefas.Controllers;

[ApiController]
[Route("/api")]
public class TestController
{
    [HttpGet]
    public String HelloWorld()
    {
        return ("Hello World");
    }
}
