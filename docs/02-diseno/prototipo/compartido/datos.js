/* Datos demo compartidos del prototipo multipantalla — Manzana Shop
 * Persisten en localStorage para probar flujos cruzados entre pestanas.
 * Solo datos ficticios.
 */
(function (global) {
  var CLAVE_ESTADO = "manzana-shop-prototipo-v2";
  var CLAVE_TEMA_CLIENTE = "manzana-shop-tema-cliente";

  var COLORES_PREDETERMINADOS = {
    claro: {
      header: "#1A1A1A",
      fondo: "#F9F9F9",
      tarjeta: "#FFFFFF",
      acento: "#111111"
    },
    oscuro: {
      header: "#1A1A1A",
      fondo: "#0B0B0C",
      tarjeta: "#1C1C1E",
      acento: "#F5F5F7"
    }
  };

  var HEX_COLORES_IPHONE = {
    "Negro": "#262629",
    "Blanco": "#ECECEE",
    "Azul": "#8AB4DF",
    "Azul Sierra": "#9BB5CE",
    "Azul Pacífico": "#3B5972",
    "Ultramarino": "#6B7DE0",
    "Rosa": "#F4B9C6",
    "Verde": "#A8C6AE",
    "Verde Alpino": "#505E4E",
    "Verde Azulado": "#7FA8A6",
    "Morado": "#C6B8DE",
    "Morado Oscuro": "#5A4A68",
    "Amarillo": "#F2DF8D",
    "Dorado": "#DFCAA0",
    "Plata": "#D9D9DC",
    "Grafito": "#4B4B4E",
    "Rojo": "#C94040",
    "Titanio Natural": "#B9B4AA",
    "Titanio Negro": "#2C2C2E",
    "Titanio Blanco": "#EBEBE8",
    "Titanio Desierto": "#C7AE92",
    "Titanio Azul": "#5B6E82",
    "Cobre": "#B87A56"
  };

  var CAPACIDADES_OPCIONES = [64, 128, 256, 512, 1024];
  var CONDICIONES_OPCIONES = [
    { valor: "nuevo", etiqueta: "Nuevo" },
    { valor: "seminuevo", etiqueta: "Seminuevo" },
    { valor: "usado", etiqueta: "Usado" }
  ];
  var ESTADOS_OPCIONES = [
    { valor: "disponible", etiqueta: "Disponible" },
    { valor: "reservado", etiqueta: "Reservado" },
    { valor: "vendido", etiqueta: "Vendido" }
  ];

  var RANGOS_PRECIO = [
    { id: "", etiqueta: "Todos los precios", min: null, max: null },
    { id: "0-400", etiquetaUsd: "Hasta 400 USD", min: 0, max: 400 },
    { id: "400-600", etiquetaUsd: "400 – 600 USD", min: 400, max: 600 },
    { id: "600-800", etiquetaUsd: "600 – 800 USD", min: 600, max: 800 },
    { id: "800-1000", etiquetaUsd: "800 – 1.000 USD", min: 800, max: 1000 },
    { id: "1000-1200", etiquetaUsd: "1.000 – 1.200 USD", min: 1000, max: 1200 },
    { id: "1200-1500", etiquetaUsd: "1.200 – 1.500 USD", min: 1200, max: 1500 },
    { id: "1500-", etiquetaUsd: "Más de 1.500 USD", min: 1500, max: null }
  ];

  var BATERIAS_MINIMAS = [
    { valor: "", etiqueta: "Cualquiera" },
    { valor: "80", etiqueta: "80 % o más" },
    { valor: "85", etiqueta: "85 % o más" },
    { valor: "90", etiqueta: "90 % o más" },
    { valor: "95", etiqueta: "95 % o más" },
    { valor: "100", etiqueta: "100 %" }
  ];

  function crearEstadoInicial() {
    return {
      tienda: {
        nombre: "Manzana Shop",
        descripcion: "iPhone nuevos y usados con el estado real de cada equipo.",
        whatsapp: "59170000000",
        logoPublicId: null,
        logoInicialesDemo: "MS",
        mostrarWhatsapp: true,
        mostrarEnBs: false,
        tipoCambioBs: 6.96,
        temaPredeterminado: "sistema",
        colores: {
          claro: Object.assign({}, COLORES_PREDETERMINADOS.claro),
          oscuro: Object.assign({}, COLORES_PREDETERMINADOS.oscuro)
        }
      },
      usuario: {
        usuario: "admin@manzanashop.com",
        debeCambiarContrasena: false
      },
      modelos: [
        { id: 1, nombre: "iPhone 17 Pro Max", orden: 1, activo: true },
        { id: 2, nombre: "iPhone 17 Pro", orden: 2, activo: true },
        { id: 3, nombre: "iPhone 17", orden: 3, activo: true },
        { id: 4, nombre: "iPhone 16 Pro Max", orden: 4, activo: true },
        { id: 5, nombre: "iPhone 16 Pro", orden: 5, activo: true },
        { id: 6, nombre: "iPhone 16", orden: 6, activo: true },
        { id: 7, nombre: "iPhone 15 Pro Max", orden: 7, activo: true },
        { id: 8, nombre: "iPhone 15 Pro", orden: 8, activo: true },
        { id: 9, nombre: "iPhone 15", orden: 9, activo: true },
        { id: 10, nombre: "iPhone 14 Pro", orden: 10, activo: true },
        { id: 11, nombre: "iPhone 14", orden: 11, activo: true },
        { id: 12, nombre: "iPhone 13 Pro", orden: 12, activo: true },
        { id: 13, nombre: "iPhone 13", orden: 13, activo: true },
        { id: 14, nombre: "iPhone 12", orden: 14, activo: true },
        { id: 15, nombre: "iPhone 11", orden: 15, activo: true },
        { id: 16, nombre: "iPhone SE (2.ª generación)", orden: 16, activo: false }
      ],
      equipos: [
        {
          id: "eq-101",
          modeloId: 4,
          capacidadGb: 1024,
          color: "Titanio Desierto",
          precioUsd: 1580,
          condicion: "nuevo",
          bateria: 100,
          piezasCambiadas: "",
          descripcion: "Sellado en caja, garantía de tienda. Incluye cable trenzado USB-C original.",
          estado: "disponible",
          imei: "354892104512340",
          fotos: [
            { id: "f-101-1", etiqueta: "Frente / Portada", tono: "#C7AE92" },
            { id: "f-101-2", etiqueta: "Cámaras", tono: "#A89075" },
            { id: "f-101-3", etiqueta: "Caja sellada", tono: "#DCD7CE" }
          ],
          creadoEn: "2026-12-21T16:20:00Z"
        },
        {
          id: "eq-102",
          modeloId: 8,
          capacidadGb: 256,
          color: "Titanio Natural",
          precioUsd: 1150,
          condicion: "seminuevo",
          bateria: 94,
          piezasCambiadas: "Ninguna",
          descripcion: "Impecable, sin rayas en pantalla ni marco. Todo original.",
          estado: "disponible",
          imei: "356938035643809",
          fotos: [
            { id: "f-102-1", etiqueta: "Portada", tono: "#B9B4AA" },
            { id: "f-102-2", etiqueta: "Pantalla", tono: "#2A2A2D" },
            { id: "f-102-3", etiqueta: "Laterales", tono: "#9B968C" }
          ],
          creadoEn: "2026-12-20T14:00:00Z"
        },
        {
          id: "eq-103",
          modeloId: 9,
          capacidadGb: 128,
          color: "Azul",
          precioUsd: 890,
          condicion: "nuevo",
          bateria: 100,
          piezasCambiadas: "",
          descripcion: "Nuevo en caja, liberado para todas las operadoras.",
          estado: "disponible",
          imei: "353879234252633",
          fotos: [
            { id: "f-103-1", etiqueta: "Portada", tono: "#8AB4DF" },
            { id: "f-103-2", etiqueta: "Reverso", tono: "#6F99C4" }
          ],
          creadoEn: "2026-12-19T12:15:00Z"
        },
        {
          id: "eq-104",
          modeloId: 10,
          capacidadGb: 256,
          color: "Negro",
          precioUsd: 820,
          condicion: "seminuevo",
          bateria: 88,
          piezasCambiadas: "Pantalla original",
          descripcion: "Muy cuidado, siempre usado con funda y vidrio templado.",
          estado: "reservado",
          imei: "352099001761481",
          fotos: [
            { id: "f-104-1", etiqueta: "Portada", tono: "#262629" },
            { id: "f-104-2", etiqueta: "Laterales", tono: "#3F3F44" }
          ],
          creadoEn: "2026-12-18T10:30:00Z"
        },
        {
          id: "eq-105",
          modeloId: 11,
          capacidadGb: 128,
          color: "Blanco",
          precioUsd: 620,
          condicion: "usado",
          bateria: 86,
          piezasCambiadas: "Batería nueva",
          descripcion: "Detalles mínimos en el borde superior. Funciona al 100 %.",
          estado: "disponible",
          imei: "358240051111110",
          fotos: [
            { id: "f-105-1", etiqueta: "Portada", tono: "#ECECEE" },
            { id: "f-105-2", etiqueta: "Detalle borde", tono: "#D3D3D8" }
          ],
          creadoEn: "2026-12-17T18:45:00Z"
        },
        {
          id: "eq-106",
          modeloId: 12,
          capacidadGb: 256,
          color: "Verde",
          precioUsd: 690,
          condicion: "seminuevo",
          bateria: 91,
          piezasCambiadas: "",
          descripcion: "Equipo original, sin reparaciones previas. Excelente cámara.",
          estado: "disponible",
          imei: "351756051523993",
          fotos: [
            { id: "f-106-1", etiqueta: "Portada", tono: "#A8C6AE" },
            { id: "f-106-2", etiqueta: "Reverso", tono: "#89A990" }
          ],
          creadoEn: "2026-12-16T09:10:00Z"
        },
        {
          id: "eq-107",
          modeloId: 13,
          capacidadGb: 128,
          color: "Rosa",
          precioUsd: 495,
          condicion: "usado",
          bateria: 84,
          piezasCambiadas: "Tapa trasera cambiada",
          descripcion: "Estética 9/10, Face ID y True Tone funcionando perfecto.",
          estado: "disponible",
          imei: "354123087654325",
          fotos: [
            { id: "f-107-1", etiqueta: "Portada", tono: "#F4B9C6" }
          ],
          creadoEn: "2026-12-15T15:00:00Z"
        },
        {
          id: "eq-108",
          modeloId: 14,
          capacidadGb: 64,
          color: "Azul",
          precioUsd: 360,
          condicion: "usado",
          bateria: 81,
          piezasCambiadas: "Batería nueva",
          descripcion: "Ideal para uso diario o como segundo equipo.",
          estado: "disponible",
          imei: "",
          fotos: [
            { id: "f-108-1", etiqueta: "Portada", tono: "#8AB4DF" }
          ],
          creadoEn: "2026-12-14T11:20:00Z"
        },
        {
          id: "eq-109",
          modeloId: 6,
          capacidadGb: 128,
          color: "Ultramarino",
          precioUsd: 1020,
          condicion: "nuevo",
          bateria: 100,
          piezasCambiadas: "",
          descripcion: "Recién llegado, color Ultramarino con chip A18.",
          estado: "reservado",
          imei: "359112233445568",
          fotos: [
            { id: "f-109-1", etiqueta: "Portada", tono: "#6B7DE0" }
          ],
          creadoEn: "2026-12-13T17:00:00Z"
        },
        {
          id: "eq-110",
          modeloId: 15,
          capacidadGb: 64,
          color: "Negro",
          precioUsd: 290,
          condicion: "usado",
          bateria: 79,
          piezasCambiadas: "Pantalla cambiada",
          descripcion: "Vendido recientemente (no debe aparecer en el catálogo público).",
          estado: "vendido",
          imei: "350432109876541",
          fotos: [
            { id: "f-110-1", etiqueta: "Portada", tono: "#262629" }
          ],
          creadoEn: "2026-12-10T09:00:00Z"
        }
      ]
    };
  }

  function cargarEstado() {
    try {
      var raw = localStorage.getItem(CLAVE_ESTADO);
      if (!raw) return crearEstadoInicial();
      var parsed = JSON.parse(raw);
      if (!parsed || !parsed.tienda || !Array.isArray(parsed.equipos) || !Array.isArray(parsed.modelos)) {
        return crearEstadoInicial();
      }
      return parsed;
    } catch (_err) {
      return crearEstadoInicial();
    }
  }

  function guardarEstado(estado) {
    try {
      localStorage.setItem(CLAVE_ESTADO, JSON.stringify(estado));
    } catch (_err) {
      // Silencioso en caso de navegacion restringida
    }
  }

  function restablecerDatosDemo() {
    var nuevo = crearEstadoInicial();
    guardarEstado(nuevo);
    try {
      localStorage.removeItem(CLAVE_TEMA_CLIENTE);
    } catch (_err) {
      // ignorar
    }
    return nuevo;
  }

  function normalizarTexto(texto) {
    return String(texto || "")
      .toLowerCase()
      .normalize("NFD")
      .replace(/[\u0300-\u036f]/g, "")
      .trim();
  }

  function formatearNumeroMiles(n) {
    return String(Math.round(n)).replace(/\B(?=(\d{3})+(?!\d))/g, ".");
  }

  function formatearPrecioUsd(precioUsd) {
    var numero = Number(precioUsd) || 0;
    var entero = Math.abs(numero - Math.round(numero)) < 0.001;
    if (entero) {
      return formatearNumeroMiles(numero) + " USD";
    }
    return numero.toFixed(2).replace(".", ",") + " USD";
  }

  function formatearPrecio(precioUsd, tienda) {
    if (tienda && tienda.mostrarEnBs && Number(tienda.tipoCambioBs) > 0) {
      var montoBs = Math.round((Number(precioUsd) || 0) * Number(tienda.tipoCambioBs));
      return "Bs. " + formatearNumeroMiles(montoBs);
    }
    return formatearPrecioUsd(precioUsd);
  }

  function formatearCapacidad(gb) {
    var n = Number(gb);
    if (n === 1024) return "1 TB";
    return n + " GB";
  }

  function etiquetaCondicion(condicion) {
    var encontrado = CONDICIONES_OPCIONES.find(function (c) { return c.valor === condicion; });
    return encontrado ? encontrado.etiqueta : condicion;
  }

  function etiquetaEstado(estado) {
    var encontrado = ESTADOS_OPCIONES.find(function (e) { return e.valor === estado; });
    return encontrado ? encontrado.etiqueta : estado;
  }

  function obtenerColorHex(nombreColor) {
    if (!nombreColor) return "#B9B4AA";
    if (HEX_COLORES_IPHONE[nombreColor]) return HEX_COLORES_IPHONE[nombreColor];
    var normal = normalizarTexto(nombreColor);
    var claves = Object.keys(HEX_COLORES_IPHONE);
    for (var i = 0; i < claves.length; i++) {
      if (normalizarTexto(claves[i]).indexOf(normal) !== -1 || normal.indexOf(normalizarTexto(claves[i])) !== -1) {
        return HEX_COLORES_IPHONE[claves[i]];
      }
    }
    return "#9CA3AF";
  }

  function obtenerNombreModelo(estado, modeloId) {
    var modelo = estado.modelos.find(function (m) { return m.id === Number(modeloId); });
    return modelo ? modelo.nombre : "iPhone";
  }

  function obtenerGeneracion(nombreModelo) {
    var coincidencia = String(nombreModelo || "").match(/^iPhone\s+(SE|\d+)/i);
    return coincidencia ? "iPhone " + coincidencia[1] : nombreModelo;
  }

  /* Proyeccion estricta para el catalogo publico (NUNCA expone IMEI ni vendidos) */
  function obtenerEquiposPublicos(estado) {
    return estado.equipos
      .filter(function (eq) { return eq.estado !== "vendido"; })
      .slice()
      .sort(function (a, b) {
        if (a.estado !== b.estado) {
          return a.estado === "reservado" ? 1 : -1;
        }
        return String(b.creadoEn || "").localeCompare(String(a.creadoEn || ""));
      })
      .map(function (eq) {
        return {
          id: eq.id,
          modeloId: eq.modeloId,
          modelo: obtenerNombreModelo(estado, eq.modeloId),
          capacidadGb: eq.capacidadGb,
          color: eq.color,
          precioUsd: eq.precioUsd,
          condicion: eq.condicion,
          bateria: eq.bateria,
          piezasCambiadas: eq.piezasCambiadas || null,
          descripcion: eq.descripcion || null,
          estado: eq.estado,
          fotos: Array.isArray(eq.fotos) ? eq.fotos.slice() : []
        };
      });
  }

  function obtenerEquipoPublicoPorId(estado, id) {
    var lista = obtenerEquiposPublicos(estado);
    return lista.find(function (eq) { return eq.id === id; }) || null;
  }

  function construirMensajeWhatsappEquipo(equipoPublico, tienda) {
    var precioTexto = formatearPrecio(equipoPublico.precioUsd, tienda);
    var urlEquipo = "https://manzana-shop.vercel.app/equipo/" + equipoPublico.id;
    return "Hola, me interesa el " + equipoPublico.modelo + " " +
      formatearCapacidad(equipoPublico.capacidadGb) + " (" + precioTexto + "). " + urlEquipo;
  }

  function construirMensajeWhatsappTienda(tienda) {
    return "Hola, vi el catálogo de " + tienda.nombre + " y quiero hacer una consulta.";
  }

  function validarImeiLuhn(imei) {
    var limpio = String(imei || "").replace(/\s+/g, "");
    if (!limpio) return { valido: true, mensaje: "" };
    if (!/^\d{15}$/.test(limpio)) {
      return { valido: false, mensaje: "El IMEI debe tener exactamente 15 dígitos." };
    }
    var suma = 0;
    for (var i = 0; i < 15; i++) {
      var digito = parseInt(limpio.charAt(i), 10);
      if (i % 2 === 1) {
        digito *= 2;
        if (digito > 9) digito -= 9;
      }
      suma += digito;
    }
    if (suma % 10 !== 0) {
      return { valido: false, mensaje: "El IMEI no pasa la validación de dígito de control (Luhn)." };
    }
    return { valido: true, mensaje: "" };
  }

  function obtenerColoresSugeridos(estado) {
    var vistos = {};
    var lista = [];
    Object.keys(HEX_COLORES_IPHONE).concat(
      estado.equipos.map(function (e) { return e.color; })
    ).forEach(function (c) {
      var limpio = String(c || "").trim();
      var clave = normalizarTexto(limpio);
      if (limpio && !vistos[clave]) {
        vistos[clave] = true;
        lista.push(limpio);
      }
    });
    return lista;
  }

  function obtenerEtiquetaRangoPrecio(rango, tienda) {
    if (!rango.id) return "Todos los precios";
    if (tienda && tienda.mostrarEnBs && Number(tienda.tipoCambioBs) > 0) {
      var tc = Number(tienda.tipoCambioBs);
      if (rango.min === 0 && rango.max !== null) {
        return "Hasta Bs. " + formatearNumeroMiles(rango.max * tc);
      }
      if (rango.max === null) {
        return "Más de Bs. " + formatearNumeroMiles(rango.min * tc);
      }
      return "Bs. " + formatearNumeroMiles(rango.min * tc) + " – " + formatearNumeroMiles(rango.max * tc);
    }
    return rango.etiquetaUsd;
  }

  global.ProtoDatos = {
    CLAVE_TEMA_CLIENTE: CLAVE_TEMA_CLIENTE,
    COLORES_PREDETERMINADOS: COLORES_PREDETERMINADOS,
    CAPACIDADES_OPCIONES: CAPACIDADES_OPCIONES,
    CONDICIONES_OPCIONES: CONDICIONES_OPCIONES,
    ESTADOS_OPCIONES: ESTADOS_OPCIONES,
    RANGOS_PRECIO: RANGOS_PRECIO,
    BATERIAS_MINIMAS: BATERIAS_MINIMAS,
    cargarEstado: cargarEstado,
    guardarEstado: guardarEstado,
    restablecerDatosDemo: restablecerDatosDemo,
    normalizarTexto: normalizarTexto,
    formatearNumeroMiles: formatearNumeroMiles,
    formatearPrecioUsd: formatearPrecioUsd,
    formatearPrecio: formatearPrecio,
    formatearCapacidad: formatearCapacidad,
    etiquetaCondicion: etiquetaCondicion,
    etiquetaEstado: etiquetaEstado,
    obtenerColorHex: obtenerColorHex,
    obtenerNombreModelo: obtenerNombreModelo,
    obtenerGeneracion: obtenerGeneracion,
    obtenerEquiposPublicos: obtenerEquiposPublicos,
    obtenerEquipoPublicoPorId: obtenerEquipoPublicoPorId,
    construirMensajeWhatsappEquipo: construirMensajeWhatsappEquipo,
    construirMensajeWhatsappTienda: construirMensajeWhatsappTienda,
    validarImeiLuhn: validarImeiLuhn,
    obtenerColoresSugeridos: obtenerColoresSugeridos,
    obtenerEtiquetaRangoPrecio: obtenerEtiquetaRangoPrecio
  };
})(window);
