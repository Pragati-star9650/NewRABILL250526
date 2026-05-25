using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace RABillProject.Helpers
{
    /// <summary>
    /// Stored in Session as "UserPerms" → JSON Dictionary&lt;module, int&gt;
    /// Bitmask: 1=View, 2=Edit, 4=Delete
    /// Admin role always returns true for everything.
    /// </summary>
    public static class PermHelper
    {
        private const string SessionKey = "UserPerms";

        // ── Load permissions from DB into session (call on login) ─────────────
        public static void LoadIntoSession(ISession session, List<Models.UserPermission> perms)
        {
            var dict = new Dictionary<string, int>();
            foreach (var p in perms)
            {
                int mask = 0;
                if (p.CanView)   mask |= 1;
                if (p.CanEdit)   mask |= 2;
                if (p.CanDelete) mask |= 4;
                dict[p.Module] = mask;
            }
            session.SetString(SessionKey, JsonSerializer.Serialize(dict));
        }

        // ── Read bitmask from session ─────────────────────────────────────────
        private static int Mask(ISession session, string module)
        {
            var json = session.GetString(SessionKey);
            if (string.IsNullOrEmpty(json)) return 0;
            var dict = JsonSerializer.Deserialize<Dictionary<string, int>>(json);
            return dict != null && dict.TryGetValue(module, out var m) ? m : 0;
        }

        // ── Public helpers ───────────────────────────────────────────────────
        public static bool IsAdmin(ISession session)
            => session.GetString("UserRole") == "Admin";

        public static bool CanView(ISession session, string module)
            => IsAdmin(session) || (Mask(session, module) & 1) != 0;

        public static bool CanEdit(ISession session, string module)
            => IsAdmin(session) || (Mask(session, module) & 2) != 0;

        public static bool CanDelete(ISession session, string module)
            => IsAdmin(session) || (Mask(session, module) & 4) != 0;

        // ── Convenience: full permission snapshot for layout/nav ────────────
        public static Dictionary<string, (bool View, bool Edit, bool Delete)> All(ISession session)
        {
            var result = new Dictionary<string, (bool, bool, bool)>();
            foreach (var m in Models.Modules.All)
                result[m] = (CanView(session, m), CanEdit(session, m), CanDelete(session, m));
            return result;
        }
    }
}
