using Newtonsoft.Json;
using GorselProgramlama3.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GorselProgramlama3.Services;

public class TodoFirebaseService
{
    private readonly HttpClient _http = new();

    private static string DbBaseUrl => AppConstants.FirebaseDbBaseUrl;

    private static string UserKey =>
        Services.Session.CurrentUid ?? "anonymous"; // login olmadan girilirse

    private static string Root => $"{DbBaseUrl}/todos/{UserKey}";

    public async Task<List<TodoTask>> GetAllAsync()
    {
        var json = await _http.GetStringAsync($"{Root}.json");
        if (string.IsNullOrWhiteSpace(json) || json == "null")
            return new List<TodoTask>();

        var dict = JsonConvert.DeserializeObject<Dictionary<string, TodoTask>>(json);
        var list = dict?.Values.ToList() ?? new List<TodoTask>();

        return list.OrderBy(t => t.Date).ThenBy(t => t.Time).ToList();
    }

    public async Task UpsertAsync(TodoTask task)
    {
        var json = JsonConvert.SerializeObject(task);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        await _http.PutAsync($"{Root}/{task.Id}.json", content);
    }

    public async Task DeleteAsync(string id)
    {
        await _http.DeleteAsync($"{Root}/{id}.json");
    }
}
