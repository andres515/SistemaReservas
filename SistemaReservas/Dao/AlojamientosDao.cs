using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SistemaReservas.Models;
using SistemaReservas.Models.ViewModel;
namespace SistemaReservas.Dao
{
    public class AlojamientosDao:IAlojamientosDao
    {
        private readonly ReservasDbContext dbContext;

        public AlojamientosDao(ReservasDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<List<HabitacionDisponibleViewModel>>
        ConsultarHabitacionesDisponibles(ReservaFiltroViewModel modelo)
        {
            // VALIDAR FECHAS
            if (modelo.FechaInicio == DateTime.MinValue)
            {
                throw new Exception(
                    "La fecha de inicio es obligatoria.");
            }

            if (modelo.FechaFin == DateTime.MinValue)
            {
                throw new Exception(
                    "La fecha final es obligatoria.");
            }

            // PARAMETROS
            var fechaInicio =
                new SqlParameter(
                    "@FechaInicio",
                    modelo.FechaInicio);

            var fechaFin =
                new SqlParameter(
                    "@FechaFin",
                    modelo.FechaFin);

            var cantidadPersonas =
                new SqlParameter(
                    "@CantidadPersonas",
                    modelo.NumeroPersonas);

            var idSede =
                new SqlParameter(
                    "@IdSede",
                    modelo.IdSede.HasValue
                        ? modelo.IdSede.Value
                        : DBNull.Value);

            var idTipoAlojamiento =
                new SqlParameter(
                    "@IdTipoAlojamiento",
                    modelo.IdTipoAlojamiento.HasValue
                        ? modelo.IdTipoAlojamiento.Value
                        : DBNull.Value);

            // EJECUTAR PROCEDIMIENTO
            var alojamientos =
                await dbContext
                .Set<HabitacionDisponibleViewModel>()
                .FromSqlRaw(
                    @"EXEC sp_BuscarAlojamientosDisponiblesPorPersonas
            @FechaInicio,
            @FechaFin,
            @CantidadPersonas,
            @IdSede,
            @IdTipoAlojamiento",
                    fechaInicio,
                    fechaFin,
                    cantidadPersonas,
                    idSede,
                    idTipoAlojamiento
                )
                .ToListAsync();


            // =====================================
            // CONSULTAR TARIFAS POR ALOJAMIENTO
            // =====================================

            foreach (var alojamiento in alojamientos)
            {
                decimal tarifaTotal = 0;

                using (SqlConnection connection =
     new SqlConnection(
         dbContext.Database.GetConnectionString()))
                {
                    await connection.OpenAsync();

                    using (SqlCommand command =
                        new SqlCommand(
                            "sp_ConsultarTarifasAlojamiento",
                            connection))
                    {
                        command.CommandType =
                            System.Data.CommandType.StoredProcedure;

                        command.Parameters.AddWithValue(
                            "@IdAlojamiento",
                            alojamiento.IdAlojamiento);

                        command.Parameters.AddWithValue(
                            "@FechaInicio",
                            modelo.FechaInicio);

                        command.Parameters.AddWithValue(
                            "@FechaFin",
                            modelo.FechaFin);

                        command.Parameters.AddWithValue(
                            "@CantidadPersonas",
                            modelo.NumeroPersonas);

                        command.Parameters.AddWithValue(
                            "@CantidadUnidades",
                            1);

                        using (var reader =
                            await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                tarifaTotal += Convert.ToDecimal(
                                    reader["TotalNocheCalculado"]);
                            }
                        }
                    
                
            
                    }
                }

                // GUARDAR TARIFA EN EL VIEWMODEL
                alojamiento.Tarifa =
                    tarifaTotal;
            }

            return alojamientos;
        }
        public async Task<ConfirmarReservaViewModel>
        CalcularTarifaReserva(ConfirmarReservaViewModel modelo)
        {
            using (SqlConnection connection =
                new SqlConnection(
                    dbContext.Database.GetConnectionString()))
            {
                await connection.OpenAsync();

                using (SqlCommand command =
                    new SqlCommand(
                        "sp_CalcularTarifaReserva",
                        connection))
                {
                    command.CommandType =
                        System.Data.CommandType.StoredProcedure;

                    command.Parameters.AddWithValue(
                        "@IdAlojamiento",
                        modelo.AlojamientoId);

                    command.Parameters.AddWithValue(
                        "@FechaInicio",
                        modelo.FechaInicio);

                    command.Parameters.AddWithValue(
                        "@FechaFin",
                        modelo.FechaFin);

                    command.Parameters.AddWithValue(
                        "@CantidadPersonas",
                        modelo.NumeroPersonas);

                    command.Parameters.AddWithValue(
                        "@CantidadUnidades",
                        modelo.CantidadHabitaciones);

                    using (var reader =
                        await command.ExecuteReaderAsync())
                    {
                        // PRIMER RESULTSET
                        if (await reader.ReadAsync())
                        {
                            modelo.Subtotal =
                                Convert.ToDecimal(
                                    reader["ValorTotalCalculado"]);

                            modelo.Total =
                                modelo.Subtotal;

                            modelo.TotalNoches =
                                Convert.ToInt32(
                                    reader["CantidadNoches"]);

                            modelo.NombreAlojamiento =
                                reader["NombreAlojamiento"]
                                .ToString();

                            modelo.NombreSede =
                                reader["NombreSede"]
                                .ToString();
                        }

                        // MOVER AL SEGUNDO RESULTSET
                        if (await reader.NextResultAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                // Aquí puedes leer detalles por noche
                                // si luego los necesitas
                            }
                        }
                    }
                }
            }

            return modelo;
        }

    }
}
