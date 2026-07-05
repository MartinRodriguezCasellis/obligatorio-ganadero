namespace ProyectoGanadero.DTOS.TiposSalidaAnimal
{
    public class ActualizarTipoSalidaAnimalDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}