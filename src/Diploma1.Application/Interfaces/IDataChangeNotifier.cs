namespace Diploma1.Application.Interfaces;

public interface IDataChangeNotifier
{
    Task NotifyDataChangedAsync(CancellationToken cancellationToken = default);
}
