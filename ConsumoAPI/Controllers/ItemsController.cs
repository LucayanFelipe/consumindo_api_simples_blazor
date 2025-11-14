using ConsumoAPI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace ConsumoAPI.Controllers;

public class ItemsController : Controller
{
    private readonly HttpClient _client;

    public ItemsController(IHttpClientFactory httpClientFactory)
    {
        _client = httpClientFactory.CreateClient("Items");
    }
    
    // BUSCA POR ID OU NOME
    public async Task<IActionResult> Index(string? search)
    {
        var response = await _client.GetAsync("items");

        if (!response.IsSuccessStatusCode)
            return View(new List<Item>());

        var json = await response.Content.ReadAsStringAsync();
        var items = JsonSerializer.Deserialize<List<Item>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Item>();

        // CAMPO DE BUSCA
        if (!string.IsNullOrWhiteSpace(search))
        {
            // Tenta buscar por ID primeiro
            if (int.TryParse(search, out int idBuscado))
            {
                items = items
                    .Where(i => i.Id == idBuscado)
                    .ToList();
            }
            else
            {
                // Senão busca por nome
                items = items
                    .Where(i => i.Name != null &&
                                i.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }

        return View(items);
    }


    [HttpPost]
    public async Task<IActionResult> Create(Item item)
    {
        var json = JsonSerializer.Serialize(new { name = item.Name });
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("items", content);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Erro ao criar item.");
            return View(item);
        }

        return RedirectToAction("Index");
    }
    
    // EDIT
    public async Task<IActionResult> Edit(int id)
    {
        var response = await _client.GetAsync($"items/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var json = await response.Content.ReadAsStringAsync();
        var item = JsonSerializer.Deserialize<Item>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View(item);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Item item)
    {
        var json = JsonSerializer.Serialize(new { name = item.Name });
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PutAsync($"items/{item.Id}", content);

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Erro ao atualizar item.");
            return View(item);
        }

        return RedirectToAction("Index");
    }
    
    // DELETE
    public async Task<IActionResult> Delete(int id)
    {
        var response = await _client.GetAsync($"items/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var json = await response.Content.ReadAsStringAsync();
        var item = JsonSerializer.Deserialize<Item>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return View(item);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var response = await _client.DeleteAsync($"items/{id}");

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Erro ao excluir item.");
            return await Delete(id);
        }

        return RedirectToAction("Index");
    }
}
