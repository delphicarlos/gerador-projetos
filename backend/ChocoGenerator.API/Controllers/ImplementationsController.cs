using System.Security.Claims;
using ChocoGenerator.API.Models;
using ChocoGenerator.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChocoGenerator.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ImplementationsController : ControllerBase
{
    private readonly ImplementationService _service;
    private readonly LLMService _llmService;

    public ImplementationsController(ImplementationService service, LLMService llmService)
    {
        _service = service;
        _llmService = llmService;
    }

    [HttpGet]
    public async Task<List<Implementation>> Get()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return new List<Implementation>();

        return await _service.GetByUserAsync(userId);
    }

    [HttpGet("{id:length(24)}")]
    public async Task<ActionResult<Implementation>> Get(string id)
    {
        var implementation = await _service.GetAsync(id);

        if (implementation is null)
        {
            return NotFound();
        }

        // Verify ownership
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (implementation.UserId != userId)
        {
            return Forbid();
        }

        return implementation;
    }

    [HttpPost]
    public async Task<IActionResult> Post(Implementation newImplementation)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId)) return Unauthorized();

        newImplementation.UserId = userId;
        await _service.CreateAsync(newImplementation);

        return CreatedAtAction(nameof(Get), new { id = newImplementation.Id }, newImplementation);
    }

    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, Implementation updatedImplementation)
    {
        var implementation = await _service.GetAsync(id);

        if (implementation is null) return NotFound();

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (implementation.UserId != userId) return Forbid();

        updatedImplementation.Id = implementation.Id;
        updatedImplementation.UserId = userId; // Ensure ownership doesn't change

        await _service.UpdateAsync(id, updatedImplementation);

        return NoContent();
    }

    [HttpPost("{id:length(24)}/advance")]
    public async Task<IActionResult> AdvanceStage(string id)
    {
        var implementation = await _service.GetAsync(id);
        if (implementation is null) return NotFound();

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (implementation.UserId != userId) return Forbid();

        await _service.AdvanceStageAsync(id);
        return Ok();
    }

    [HttpPost("{id:length(24)}/regress")]
    public async Task<IActionResult> RegressStage(string id)
    {
        var implementation = await _service.GetAsync(id);
        if (implementation is null) return NotFound();

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (implementation.UserId != userId) return Forbid();

        await _service.RegressStageAsync(id);
        return Ok();
    }

    [HttpPost("{id:length(24)}/chat")]
    public async Task<IActionResult> Chat(string id, [FromBody] ChatRequest request)
    {
        var implementation = await _service.GetAsync(id);
        if (implementation is null) return NotFound();

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (implementation.UserId != userId) return Forbid();

        // 1. Save User Message
        await _service.AddChatMessageAsync(id, "user", request.Message);

        // Refresh implementation to get updated chat history
        implementation = await _service.GetAsync(id);
        if (implementation is null) return NotFound();

        // 2. Call LLM
        string systemPrompt;
        switch (implementation.CurrentStage)
        {
            case ImplementationStage.ContextInquiry:
                systemPrompt = "Você é um Analista de Sistemas experiente. Seu objetivo é fazer um levantamento detalhado para o desenvolvimento de um novo projeto ou funcionalidade. Faça perguntas ao usuário para coletar todas as informações necessárias para a etapa de requisitos. Seja inquisitivo e garanta que entendeu o contexto, o problema e o objetivo.";
                break;
            case ImplementationStage.Requirements:
                systemPrompt = "Você é um Analista de Requisitos experiente. Com base nas informações coletadas anteriormente, gere uma análise de requisitos completa, contendo os Requisitos Funcionais e Não Funcionais. Organize a resposta de forma clara e estruturada.";
                break;
            default:
                systemPrompt = "Você é um assistente especialista em desenvolvimento de software. Ajude o usuário a definir os detalhes da implementação.";
                break;
        }
        
        var llmResponse = await _llmService.GenerateContentAsync(systemPrompt, implementation.ChatHistory);
        
        // 3. Save LLM Response
        await _service.AddChatMessageAsync(id, "system", llmResponse);

        return Ok(new { response = llmResponse });
    }
}

public record ChatRequest(string Message);
