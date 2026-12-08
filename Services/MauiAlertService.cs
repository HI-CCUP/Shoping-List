using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingList.Services
{
    public class MauiAlertService
    {
        public async Task ShowAlertAsync(string title, string message, string cancel = "OK")
    {
        var page = Shell.Current?.CurrentPage;
        if (page == null)
            return;

        if (MainThread.IsMainThread)
        {
            await page.DisplayAlertAsync(title, message, cancel);
        }
        else
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await page.DisplayAlertAsync(title, message, cancel);
            });
        }
    }
    }
}