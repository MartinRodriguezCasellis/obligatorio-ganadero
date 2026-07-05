namespace ProyectoGanadero.DTOS.TiposIngresoAnimal
{
    public class ActualizarTipoIngresoAnimalDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}