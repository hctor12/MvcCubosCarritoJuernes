using Microsoft.EntityFrameworkCore;
using MvcCubosCarritoJuernes.Data;
using MvcCubosCarritoJuernes.Models;

#region SP

/*DELIMITER //

CREATE PROCEDURE SP_EDIT_CUBO(
    IN p_idCubo INT,
    IN p_nombre VARCHAR(500),
    IN p_modelo VARCHAR(500),
    IN p_marca VARCHAR(500),
    IN p_imagen VARCHAR(500),
    IN p_precio INT
)
BEGIN
    UPDATE CUBOS 
    SET 
        nombre = p_nombre,
        modelo = p_modelo,
        marca = p_marca,
        imagen = p_imagen,
        precio = p_precio
    WHERE idCubo = p_idCubo;
END //

DELIMITER;


DELIMITER //

CREATE PROCEDURE SP_INSERT_CUBO(
    IN p_idCubo INT,
    IN p_nombre VARCHAR(500),
    IN p_modelo VARCHAR(500),
    IN p_marca VARCHAR(500),
    IN p_imagen VARCHAR(500),
    IN p_precio INT
)
BEGIN
    INSERT INTO CUBOS 
    VALUES( 
        p_idCubo,
        p_nombre,
        p_modelo,
        p_marca,
        p_imagen,
        p_precio
    );
END //

DELIMITER;
*/


#endregion

namespace MvcCubosCarritoJuernes.Repositories
{
    public class RepositoryCubos
    {
        private CubosContext context;

        public RepositoryCubos(CubosContext context)
        {
            this.context = context;
        }

        public async Task<List<Cubo>> GetCubosAsync()
        {
            var consulta = from datos in this.context.Cubos
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Cubo> FindCuboAsync(int idCubo)
        {
            var consulta = from datos in this.context.Cubos
                           where datos.idCubo == idCubo
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task<List<Cubo>> GetCubosSessionAsync
            (List<int> idsCubos)
        {
            var consulta = from datos in this.context.Cubos
                           where idsCubos.Contains(datos.idCubo)
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task EditCuboAsync(Cubo cubo)
        {
            string sql = "CALL SP_EDIT_CUBO({0}, {1}, {2}, {3}, {4}, {5})";
            await this.context.Database.ExecuteSqlRawAsync(sql, cubo.idCubo, cubo.nombre, cubo.modelo, cubo.marca, cubo.imagen, cubo.precio);
        }

        public async Task CreateCuboAsync(Cubo cubo)
        {
            string sql = "CALL SP_INSERT_CUBO({0}, {1}, {2}, {3}, {4}, {5})";
            int idMax = GetMaxID() + 1;
            await this.context.Database.ExecuteSqlRawAsync(sql, idMax, cubo.nombre, cubo.modelo, cubo.marca, cubo.imagen, cubo.precio);
        }

        public int GetMaxID()
        {
            var consulta = from datos in this.context.Cubos select datos.idCubo;
            return consulta.Max();
        }

        public int GetMaxIDCompra()
        {
            var consulta = from datos in this.context.Compras select datos.idCompra;
            return consulta.Max();
        }

        public async Task CreateCompraAsync(Compra compra)
        {
            this.context.Compras.Add(compra);
            await this.context.SaveChangesAsync();
        }
    }
}
