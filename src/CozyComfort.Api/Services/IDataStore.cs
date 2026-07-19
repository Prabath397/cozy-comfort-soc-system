using CozyComfort.Api.Models;

namespace CozyComfort.Api.Services;

public interface IDataStore
{
    AppData Read();
    void Write(AppData data);
}
