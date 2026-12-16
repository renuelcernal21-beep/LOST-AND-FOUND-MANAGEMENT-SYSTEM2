using System;
using System.ComponentModel;

namespace WinFormsApp1
{
    public class CampusItem
    {
        public string ItemName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;         
        public string Category { get; set; } = string.Empty;     
        public string Location { get; set; } = string.Empty;    
        public string DateReported { get; set; } = string.Empty; 
        public string Status { get; set; } = string.Empty;       
        public string Description { get; set; } = string.Empty;
    }

    public static class CampusStore
    {
        public static BindingList<CampusItem> Items { get; } = new BindingList<CampusItem>
        {
            new CampusItem { ItemName = "Wallet", Type = "Lost", Category = "Personal Belongings", Location = "Library", DateReported = "2026-11-10", Status = "Unclaimed", Description = "Brown leather wallet" },
            new CampusItem { ItemName = "Phone", Type = "Found", Category = "Electronics", Location = "Canteen", DateReported = "2026-11-11", Status = "Unclaimed", Description = "Black Android phone" },
            new CampusItem { ItemName = "ID Card", Type = "Found", Category = "IDs / Documents", Location = "Registrar", DateReported = "2026-11-12", Status = "Claimed", Description = "Student ID" },
            new CampusItem { ItemName = "Backpack", Type = "Lost", Category = "Bags", Location = "Gym", DateReported = "2026-11-13", Status = "Unclaimed", Description = "Grey backpack" },
            new CampusItem { ItemName = "Headphones", Type = "Found", Category = "Electronics", Location = "Lab 2", DateReported = "2026-11-14", Status = "Unclaimed", Description = "Wireless headphones" }
        };

        public static event Action? ItemsChanged;

        public static void AddItem(CampusItem item)
        {
            if (item == null) return;

            Items.Insert(0, item); 
            ItemsChanged?.Invoke();
        }
        public static class UserStore
        {
            public static Dictionary<string, string> Users { get; } = new() { ["admin"] = "1234" };
        }

        public static class AppSettings
        {
            public static string SystemName { get; set; } = "CAMPUS FIND";
            public static bool ConfirmDelete { get; set; } = true;
        }
    }
}