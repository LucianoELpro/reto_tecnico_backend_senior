namespace Notificaciones.Application.Plantillas;

public sealed class PlantillaFinalizado : PlantillaBase
{
    protected override string Resultado => "Finalizado";

    protected override string Color => "#1a7f37";

    protected override string Asunto(string idCarga) => $"Carga #{idCarga} procesada correctamente";

    protected override string Mensaje() => "Tu archivo se procesó. Puedes revisar los productos insertados y las filas con observaciones en el detalle de la carga.";
}

public sealed class PlantillaRechazada : PlantillaBase
{
    protected override string Resultado => "Rechazada";

    protected override string Color => "#b35900";

    protected override string Asunto(string idCarga) => $"Carga #{idCarga} rechazada";

    protected override string Mensaje() => "El archivo contiene periodos que ya fueron cargados antes. No se insertó ningún producto.";
}

public sealed class PlantillaBloqueada : PlantillaBase
{
    protected override string Resultado => "Bloqueada";

    protected override string Color => "#8250df";

    protected override string Asunto(string idCarga) => $"Carga #{idCarga} bloqueada";

    protected override string Mensaje() => "Otra carga estaba procesando alguno de los mismos periodos. Vuelve a subir el archivo en unos minutos.";
}

public sealed class PlantillaFallida : PlantillaBase
{
    protected override string Resultado => "Fallida";

    protected override string Color => "#cf222e";

    protected override string Asunto(string idCarga) => $"Carga #{idCarga} con error";

    protected override string Mensaje() => "No se pudo procesar el archivo. Revisa el detalle; si el formato es correcto, vuelve a intentarlo.";
}
