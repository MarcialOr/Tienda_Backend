﻿using System;
using System.Collections.Generic;

namespace API.Models;

//Models/Categoria.cs
public partial class Producto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal Precio { get; set; }

    public int CategoriaId { get; set; }

    public virtual Categoria? Categoria { get; set; }

    public ICollection<Compra> Compras { get; set; } = new List<Compra>();


}