using System.Globalization;
namespace Repsol.ServiceStations.u202417747.Shared.Interfaces.REST;

public static class ResponseMessages
{
    public static string Localize(string message) => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "es"
        ? message switch
        {
            "Fuel pump station requires calibration" => "El surtidor requiere calibración",
            "Fuel pump station not found" => "No se encontró el surtidor",
            "Fuel pump station is busy" => "El surtidor está ocupado",
            "Invalid pump station id" => "Identificador de surtidor inválido",
            "Volume must be greater than zero" => "El volumen debe ser mayor que cero",
            "Price must be greater than zero" => "El precio debe ser mayor que cero",
            "Invalid attendant code" => "Código de empleado inválido",
            "Invalid dispense status" => "Estado de despacho inválido",
            "StartedAt cannot be in the future" => "La fecha no puede ser futura",
            "Invalid StartedAt format" => "Formato de fecha inválido",
            "Dispense already exists" => "El despacho ya existe",
            "Invalid request body" => "Cuerpo de solicitud inválido",
            "Unexpected server error" => "Error interno del servidor",
            "Concurrent operation; retry the request" => "Operación concurrente; reintente la solicitud",
            _ => message
        } : message;
}
