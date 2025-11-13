using Core.CrossCuttingConcerns.Exceptions.Types;

namespace Core.CrossCuttingConcerns.Exceptions.Handlers;

public abstract class ExceptionHandler
{
    public Task HandleExceptionAsync(Exception exception) =>
        exception switch
        {
            BusinessException businessException => HandleException(businessException),          // 1.
            ValidationException validationException => HandleException(validationException),    // 2.
            _ => HandleException(exception)                                             
            //Validation Exc. olabilir, Auth. Exception, Not Found Excp olabilir burada
        };

    protected abstract Task HandleException(BusinessException businessException); //1. ise gelen burası çalışacak
    protected abstract Task HandleException(ValidationException validationException);      //2. ise gelen burası çalışacak
    protected abstract Task HandleException(Exception exception);                 
}
