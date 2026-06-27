namespace CrowdQueue.Api.Services;

//Возможные исходы попытки удалить трек
public enum DeleteResult
{
    Success,
    NotFound,
    Forbidden
}
