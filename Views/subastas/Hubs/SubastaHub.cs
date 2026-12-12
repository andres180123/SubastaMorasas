using Microsoft.AspNetCore.SignalR;

namespace SubastaMorasas.Hubs
{
    public class SubastaHub : Hub
    {
        public async Task UnirseASubasta(int idSubasta)
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                $"subasta-{idSubasta}"
            );
        }

        public async Task SalirDeSubasta(int idSubasta)
        {
            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                $"subasta-{idSubasta}"
            );
        }
    }
}