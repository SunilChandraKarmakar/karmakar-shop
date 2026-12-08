namespace KarmakarShopBackend.Shared.Services
{
    public static class IPHelper
    {
        public static string GetIpAddress(HttpContext? context)
        {
            if (context == null)
                return "UNKNOWN";

            try
            {
                var ipAddress = context.Connection.RemoteIpAddress;

                if (ipAddress == null)
                    return "UNKNOWN";

                // Convert IPv6 localhost/IPv4 mapped
                if (ipAddress.IsIPv4MappedToIPv6)
                    ipAddress = ipAddress.MapToIPv4();

                // Handle localhost
                if (IPAddress.IsLoopback(ipAddress))
                    return GetLocalIpAddress();

                return ipAddress.ToString();
            }
            catch
            {
                return "UNKNOWN";
            }
        }

        private static string GetLocalIpAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());

            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                    return ip.ToString();
            }

            return "127.0.0.1";
        }
    }
}