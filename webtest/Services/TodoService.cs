using System.Collections.Generic;
using System.Linq;
using webtest.Models;

namespace webtest.Services
{
    // Simple in-memory service for demo. Replace with DB later if cần.
    public static class TodoService
    {
        private static readonly List<TodoItem> _items = new()
        {
            new TodoItem { MaCongViec = 1, TenCongViec = "Đi chợ", TrangThai = true },
            new TodoItem { MaCongViec = 2, TenCongViec = "Chơi thể thao", TrangThai = false },
            new TodoItem { MaCongViec = 3, TenCongViec = "Chơi game", TrangThai = false },
            new TodoItem { MaCongViec = 4, TenCongViec = "Học bài", TrangThai = true }
        };

        public static IEnumerable<TodoItem> GetAll() => _items;

        public static TodoItem? GetById(int id) => _items.FirstOrDefault(x => x.MaCongViec == id);

        // Allow inserting at a specific MaCongViec (position). If MaCongViec is 0 or out of range, append.
        public static void Add(TodoItem item)
        {
            // If user didn't provide a MaCongViec (default 0) then append
            if (item.MaCongViec <= 0)
            {
                _items.Add(new TodoItem
                {
                    MaCongViec = _items.Count == 0 ? 1 : _items.Max(x => x.MaCongViec) + 1,
                    TenCongViec = item.TenCongViec,
                    TrangThai = item.TrangThai
                });
            }
            else
            {
                // Determine the zero-based index to insert at, clamp into [0, _items.Count]
                var insertIndex = item.MaCongViec - 1;
                if (insertIndex < 0) insertIndex = 0;
                if (insertIndex > _items.Count) insertIndex = _items.Count;

                _items.Insert(insertIndex, new TodoItem
                {
                    MaCongViec = item.MaCongViec,
                    TenCongViec = item.TenCongViec,
                    TrangThai = item.TrangThai
                });
            }

            // Normalize IDs to be sequential 1..N based on current order
            ReassignIds();
        }

        // Update by originalId is handled elsewhere; keep existing Update behavior (by Id)
        public static void Update(int originalId, TodoItem item)
        {
            var existing = GetById(item.MaCongViec);
            if (existing is null) return;
            existing.TenCongViec = item.TenCongViec;
            existing.TrangThai = item.TrangThai;
            ReassignIds();
        }

        public static void Delete(int id)
        {
            var e = GetById(id);
            if (e != null) _items.Remove(e);
            ReassignIds();
        }

        private static void ReassignIds()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].MaCongViec = i + 1;
            }
        }
    }
}