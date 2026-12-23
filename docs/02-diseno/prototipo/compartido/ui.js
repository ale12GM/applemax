/* Utilidades de interfaz compartidas del prototipo multipantalla — Manzana Shop
 * Barra de navegacion entre pantallas, tema claro/oscuro, contraste automatico WCAG,
 * iconos SVG (estilo Lucide) y componentes reutilizables.
 */
(function (global) {
  var ICONOS = {
    inicio: '<path d="M3 10.5L12 3l9 7.5V20a1 1 0 0 1-1 1h-5v-6H9v6H4a1 1 0 0 1-1-1z"/>',
    buscar: '<circle cx="11" cy="11" r="7"/><path d="m20 20-3.8-3.8"/>',
    tienda: '<path d="M4 9l1.2-5h13.6L20 9"/><path d="M4 9v10a1 1 0 0 0 1 1h14a1 1 0 0 0 1-1V9"/><path d="M4 9h16"/><path d="M9 20v-5h6v5"/>',
    sol: '<circle cx="12" cy="12" r="4"/><path d="M12 2v2M12 20v2M4.93 4.93l1.41 1.41M17.66 17.66l1.41 1.41M2 12h2M20 12h2M4.93 19.07l1.41-1.41M17.66 6.34l1.41-1.41"/>',
    luna: '<path d="M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z"/>',
    bateria: '<rect x="2" y="7" width="18" height="10" rx="2"/><path d="M22 11v2"/>',
    chip: '<rect x="6" y="6" width="12" height="12" rx="2"/><path d="M9 2v4M15 2v4M9 18v4M15 18v4M2 9h4M2 15h4M18 9h4M18 15h4"/>',
    atras: '<path d="M19 12H5"/><path d="m12 19-7-7 7-7"/>',
    cuadricula: '<rect x="3" y="3" width="7" height="7" rx="1.5"/><rect x="14" y="3" width="7" height="7" rx="1.5"/><rect x="3" y="14" width="7" height="7" rx="1.5"/><rect x="14" y="14" width="7" height="7" rx="1.5"/>',
    whatsapp: '<path d="M20.5 11.6a8.5 8.5 0 0 1-12.6 7.5L3 20.5l1.4-4.7A8.5 8.5 0 1 1 20.5 11.6z"/>',
    cerrar: '<path d="M18 6 6 18"/><path d="m6 6 12 12"/>',
    mas: '<path d="M12 5v14"/><path d="M5 12h14"/>',
    copiar: '<rect x="9" y="9" width="12" height="12" rx="2"/><path d="M5 15H4a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h9a2 2 0 0 1 2 2v1"/>',
    alerta: '<path d="m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3Z"/><path d="M12 9v4"/><path d="M12 17h.01"/>'
  };

  var PANTALLAS = [
    { archivo: "index.html", nombre: "Todas las pantallas (Índice)", grupo: "Índice", badge: "estado", ruta: "prototipo/index.html" },
    { archivo: "publico-inicio.html", nombre: "Inicio (Catálogo)", grupo: "Público · Cliente", badge: "publico", ruta: "/" },
    { archivo: "publico-buscar.html", nombre: "Buscar y filtros", grupo: "Público · Cliente", badge: "publico", ruta: "/buscar" },
    { archivo: "publico-detalle.html", nombre: "Detalle del equipo", grupo: "Público · Cliente", badge: "publico", ruta: "/equipo/[id]" },
    { archivo: "publico-detalle-no-disponible.html", nombre: "Equipo no disponible (404)", grupo: "Público · Cliente", badge: "publico", ruta: "/equipo/[id] (404)" },
    { archivo: "publico-tienda.html", nombre: "Tienda", grupo: "Público · Cliente", badge: "publico", ruta: "/tienda" },
    { archivo: "panel-iniciar-sesion.html", nombre: "Iniciar sesión", grupo: "Vendedor · Acceso", badge: "vendedor", ruta: "/panel/iniciar-sesion" },
    { archivo: "panel-cambiar-credenciales.html", nombre: "Cambio obligatorio (1.er ingreso)", grupo: "Vendedor · Acceso", badge: "vendedor", ruta: "/panel/cambiar-credenciales" },
    { archivo: "panel-equipos.html", nombre: "Equipos", grupo: "Vendedor · Panel", badge: "vendedor", ruta: "/panel/equipos" },
    { archivo: "panel-equipo-formulario.html", nombre: "Modal: Agregar / Editar iPhone", grupo: "Vendedor · Panel", badge: "vendedor", ruta: "/panel/equipos (modal)" },
    { archivo: "panel-equipo-eliminar.html", nombre: "Modal: Confirmar eliminación", grupo: "Vendedor · Panel", badge: "vendedor", ruta: "/panel/equipos (modal)" },
    { archivo: "panel-modelos.html", nombre: "Subpestaña: Modelos", grupo: "Vendedor · Panel", badge: "vendedor", ruta: "/panel/modelos" },
    { archivo: "panel-mi-tienda.html", nombre: "Mi tienda", grupo: "Vendedor · Panel", badge: "vendedor", ruta: "/panel/mi-tienda" },
    { archivo: "panel-cuenta.html", nombre: "Cuenta", grupo: "Vendedor · Panel", badge: "vendedor", ruta: "/panel/cuenta" },
    { archivo: "estados-y-errores.html", nombre: "Estados vacíos, carga y errores", grupo: "Transversal · RF-23", badge: "estado", ruta: "transversal" }
  ];

  var CLAVE_BARRA_PLEGADA = "manzana-shop-barra-plegada";

  function esc(valor) {
    return String(valor == null ? "" : valor).replace(/[&<>"']/g, function (ch) {
      return ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" })[ch];
    });
  }

  function icono(nombre, tam) {
    var s = tam || 22;
    var path = ICONOS[nombre] || "";
    return '<svg width="' + s + '" height="' + s + '" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' + path + "</svg>";
  }

  function iniciales(nombre) {
    var partes = String(nombre || "MS").trim().split(/\s+/);
    if (partes.length === 1) return partes[0].slice(0, 2).toUpperCase();
    return (partes[0][0] + partes[1][0]).toUpperCase();
  }

  function parseHex(hex) {
    var limpio = String(hex || "#111111").replace("#", "");
    if (limpio.length === 3) {
      limpio = limpio[0] + limpio[0] + limpio[1] + limpio[1] + limpio[2] + limpio[2];
    }
    var n = parseInt(limpio, 16);
    if (isNaN(n)) return [17, 17, 17];
    return [(n >> 16) & 255, (n >> 8) & 255, n & 255];
  }

  function luminanciaRelativa(hex) {
    var rgb = parseHex(hex);
    function canal(v) {
      var x = v / 255;
      return x <= 0.03928 ? x / 12.92 : Math.pow((x + 0.055) / 1.055, 2.4);
    }
    return 0.2126 * canal(rgb[0]) + 0.7152 * canal(rgb[1]) + 0.0722 * canal(rgb[2]);
  }

  function textoContrastado(hexFondo) {
    return luminanciaRelativa(hexFondo) > 0.4 ? "#111111" : "#FFFFFF";
  }

  function mezclarHex(hexA, hexB, pesoA) {
    var a = parseHex(hexA);
    var b = parseHex(hexB);
    var p = Math.max(0, Math.min(1, pesoA));
    var r = Math.round(a[0] * p + b[0] * (1 - p));
    var g = Math.round(a[1] * p + b[1] * (1 - p));
    var bl = Math.round(a[2] * p + b[2] * (1 - p));
    function h(v) { return ("0" + v.toString(16)).slice(-2); }
    return "#" + h(r) + h(g) + h(bl);
  }

  function resolverTema(tienda) {
    try {
      var elegido = localStorage.getItem(ProtoDatos.CLAVE_TEMA_CLIENTE);
      if (elegido === "claro" || elegido === "oscuro") return elegido;
    } catch (_err) {
      // ignorar
    }
    if (tienda && (tienda.temaPredeterminado === "claro" || tienda.temaPredeterminado === "oscuro")) {
      return tienda.temaPredeterminado;
    }
    if (window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches) {
      return "oscuro";
    }
    return "claro";
  }

  function aplicarTemaYColores(tienda, overrideTema) {
    var tema = overrideTema || resolverTema(tienda);
    var root = document.documentElement;
    root.setAttribute("data-tema", tema);

    var colores = (tienda && tienda.colores && tienda.colores[tema]) || ProtoDatos.COLORES_PREDETERMINADOS[tema];
    var defaults = ProtoDatos.COLORES_PREDETERMINADOS[tema];

    root.style.setProperty("--color-header", colores.header);
    root.style.setProperty("--color-fondo", colores.fondo);
    root.style.setProperty("--color-tarjeta", colores.tarjeta);
    root.style.setProperty("--color-acento", colores.acento);
    root.style.setProperty("--color-texto-header", textoContrastado(colores.header));
    root.style.setProperty("--color-texto-acento", textoContrastado(colores.acento));

    var esDefaultTarjeta = colores.tarjeta.toLowerCase() === defaults.tarjeta.toLowerCase();
    var esDefaultFondo = colores.fondo.toLowerCase() === defaults.fondo.toLowerCase();

    if (esDefaultTarjeta && esDefaultFondo) {
      if (tema === "claro") {
        root.style.setProperty("--color-texto", "#111111");
        root.style.setProperty("--color-texto-secundario", "#8E8E93");
        root.style.setProperty("--color-texto-pequeno", "#6E6E73");
        root.style.setProperty("--color-borde", "#E5E5EA");
        root.style.setProperty("--color-borde-tarjeta", "transparent");
        root.style.setProperty("--color-pildora", "#FFFFFF");
      } else {
        root.style.setProperty("--color-texto", "#F5F5F7");
        root.style.setProperty("--color-texto-secundario", "#9A9AA1");
        root.style.setProperty("--color-texto-pequeno", "#9A9AA1");
        root.style.setProperty("--color-borde", "#2C2C2E");
        root.style.setProperty("--color-borde-tarjeta", "#2C2C2E");
        root.style.setProperty("--color-pildora", "#2C2C2E");
      }
    } else {
      var tx = textoContrastado(colores.tarjeta);
      root.style.setProperty("--color-texto", tx);
      root.style.setProperty("--color-texto-secundario", mezclarHex(tx, colores.tarjeta, 0.56));
      root.style.setProperty("--color-texto-pequeno", mezclarHex(tx, colores.tarjeta, 0.68));
      root.style.setProperty("--color-borde", mezclarHex(tx, colores.tarjeta, 0.16));
      root.style.setProperty("--color-borde-tarjeta", mezclarHex(tx, colores.tarjeta, 0.12));
      root.style.setProperty("--color-pildora", mezclarHex(tx, colores.tarjeta, 0.08));
    }

    return tema;
  }

  function alternarTema(tienda) {
    var actual = document.documentElement.getAttribute("data-tema") || resolverTema(tienda);
    var siguiente = actual === "oscuro" ? "claro" : "oscuro";
    try {
      localStorage.setItem(ProtoDatos.CLAVE_TEMA_CLIENTE, siguiente);
    } catch (_err) {
      // ignorar
    }
    aplicarTemaYColores(tienda, siguiente);
    actualizarIconosTema();
    return siguiente;
  }

  function actualizarIconosTema() {
    var esOscuro = document.documentElement.getAttribute("data-tema") === "oscuro";
    var btns = document.querySelectorAll('[data-proto-tema="1"]');
    btns.forEach(function (b) {
      b.innerHTML = icono(esOscuro ? "sol" : "luna", 22);
      b.setAttribute("aria-label", esOscuro ? "Cambiar a modo claro" : "Cambiar a modo oscuro");
    });
  }

  function renderBarraProto(archivoActual, htmlExtras) {
    var info = PANTALLAS.find(function (p) { return p.archivo === archivoActual; }) || PANTALLAS[0];
    var plegada = false;
    try {
      plegada = sessionStorage.getItem(CLAVE_BARRA_PLEGADA) === "1";
    } catch (_err) {
      plegada = false;
    }

    var grupos = {};
    var ordenGrupos = [];
    PANTALLAS.forEach(function (p) {
      if (!grupos[p.grupo]) {
        grupos[p.grupo] = [];
        ordenGrupos.push(p.grupo);
      }
      grupos[p.grupo].push(p);
    });

    var opcionesHtml = ordenGrupos.map(function (g) {
      var opts = grupos[g].map(function (p) {
        return '<option value="' + esc(p.archivo) + '"' + (p.archivo === archivoActual ? " selected" : "") + ">" + esc(p.nombre) + "</option>";
      }).join("");
      return '<optgroup label="' + esc(g) + '">' + opts + "</optgroup>";
    }).join("");

    var etiquetaBadge = info.badge === "publico" ? "Público" : (info.badge === "vendedor" ? "Vendedor" : "Proto");

    if (plegada) {
      return '<button type="button" class="barra-proto-plegada" id="btnMostrarBarraProto">' +
        icono("cuadricula", 14) + " Mostrar barra del prototipo</button>";
    }

    var esIndice = archivoActual === "index.html";
    return '<div class="barra-proto" role="region" aria-label="Navegación del prototipo">' +
      '<div class="barra-proto-interna">' +
      (esIndice ? "" : '<a class="barra-proto-btn primario" href="index.html">' + icono("cuadricula", 14) + " Todas las pantallas</a>") +
      (esIndice ? "" : '<button type="button" class="barra-proto-btn" id="btnAtrasProto">' + icono("atras", 14) + " Atrás</button>") +
      '<select class="barra-proto-select" id="selectSaltoProto" aria-label="Ir a otra pantalla del prototipo">' + opcionesHtml + "</select>" +
      '<span class="barra-proto-badge ' + esc(info.badge) + '">' + esc(etiquetaBadge) + "</span>" +
      '<span class="barra-proto-ruta">' + esc(info.ruta) + "</span>" +
      '<div class="barra-proto-extras">' +
      (htmlExtras || "") +
      '<button type="button" class="barra-proto-btn" id="btnOcultarBarraProto" title="Ocultar barra para vista limpia">Ocultar</button>' +
      "</div>" +
      "</div></div>";
  }

  function enlazarBarraProto(archivoActual) {
    var btnAtras = document.getElementById("btnAtrasProto");
    if (btnAtras) {
      btnAtras.addEventListener("click", function () {
        if (window.history.length > 1 && document.referrer) {
          window.history.back();
        } else {
          window.location.href = "index.html";
        }
      });
    }

    var sel = document.getElementById("selectSaltoProto");
    if (sel) {
      sel.addEventListener("change", function () {
        if (sel.value && sel.value !== archivoActual) {
          window.location.href = sel.value;
        }
      });
    }

    var btnOcultar = document.getElementById("btnOcultarBarraProto");
    if (btnOcultar) {
      btnOcultar.addEventListener("click", function () {
        try { sessionStorage.setItem(CLAVE_BARRA_PLEGADA, "1"); } catch (_err) {}
        window.location.reload();
      });
    }

    var btnMostrar = document.getElementById("btnMostrarBarraProto");
    if (btnMostrar) {
      btnMostrar.addEventListener("click", function () {
        try { sessionStorage.removeItem(CLAVE_BARRA_PLEGADA); } catch (_err) {}
        window.location.reload();
      });
    }

    document.querySelectorAll('[data-proto-tema="1"]').forEach(function (b) {
      b.addEventListener("click", function () {
        var st = ProtoDatos.cargarEstado();
        alternarTema(st.tienda);
      });
    });
    actualizarIconosTema();
  }

  function renderLogo(tienda, grande) {
    var cls = grande ? "logo-caja grande" : "logo-caja";
    if (tienda && tienda.logoPublicId) {
      return '<div class="' + cls + '" style="background:var(--color-acento);color:var(--color-texto-acento);">' +
        esc(iniciales(tienda.nombre)) + "</div>";
    }
    return '<div class="' + cls + '">' + esc(iniciales(tienda ? tienda.nombre : "MS")) + "</div>";
  }

  function renderEncabezadoPublico(tienda, vistaActiva) {
    var esOscuro = document.documentElement.getAttribute("data-tema") === "oscuro";
    var nav = [
      { id: "inicio", label: "Inicio", href: "publico-inicio.html" },
      { id: "buscar", label: "Buscar", href: "publico-buscar.html" },
      { id: "tienda", label: "Tienda", href: "publico-tienda.html" }
    ];
    var tabs = nav.map(function (n) {
      return '<a href="' + n.href + '" class="' + (vistaActiva === n.id ? "activa" : "") + '">' + esc(n.label) + "</a>";
    }).join("");

    return '<header class="encabezado"><div class="encabezado-interior">' +
      '<a href="publico-inicio.html" style="display:flex;align-items:center;gap:10px;flex:1;min-width:0;">' +
      renderLogo(tienda, false) +
      '<h1 class="encabezado-titulo">' + esc(tienda.nombre) + "</h1></a>" +
      '<nav class="pestanas-header" aria-label="Navegación principal">' + tabs + "</nav>" +
      '<a href="publico-buscar.html" class="btn-icono" aria-label="Buscar equipos">' + icono("buscar", 22) + "</a>" +
      '<button type="button" class="btn-icono" data-proto-tema="1" aria-label="Cambiar modo de color">' +
      icono(esOscuro ? "sol" : "luna", 22) + "</button>" +
      "</div></header>";
  }

  function renderBarraInferior(vistaActiva) {
    var items = [
      { id: "inicio", label: "Inicio", href: "publico-inicio.html", icon: "inicio" },
      { id: "buscar", label: "Buscar", href: "publico-buscar.html", icon: "buscar" },
      { id: "tienda", label: "Tienda", href: "publico-tienda.html", icon: "tienda" }
    ];
    return '<nav class="barra-inferior" aria-label="Navegación inferior">' +
      items.map(function (it) {
        return '<a href="' + it.href + '" class="' + (vistaActiva === it.id ? "activa" : "") + '">' +
          icono(it.icon, 26) + "<span>" + esc(it.label) + "</span></a>";
      }).join("") + "</nav>";
  }

  function renderEncabezadoPanel(tienda, pestanaActiva, opciones) {
    var opts = opciones || {};
    var esOscuro = document.documentElement.getAttribute("data-tema") === "oscuro";
    var header = '<header class="encabezado"><div class="encabezado-interior">' +
      '<a href="panel-equipos.html" style="display:flex;align-items:center;gap:10px;flex:1;min-width:0;">' +
      renderLogo(tienda, false) +
      '<h1 class="encabezado-titulo">Panel · ' + esc(tienda.nombre) + "</h1></a>" +
      '<button type="button" class="btn-icono" data-proto-tema="1" aria-label="Cambiar modo de color">' +
      icono(esOscuro ? "sol" : "luna", 22) + "</button>" +
      "</div></header>";

    if (opts.ocultarChips) return header;

    var tabs = [
      { id: "equipos", label: "Equipos", href: "panel-equipos.html" },
      { id: "mi-tienda", label: "Mi tienda", href: "panel-mi-tienda.html" },
      { id: "cuenta", label: "Cuenta", href: "panel-cuenta.html" }
    ];
    var chips = '<div class="contenedor" style="padding-bottom:0;">' +
      '<nav class="fila-chips" aria-label="Secciones del panel">' +
      tabs.map(function (t) {
        return '<a href="' + t.href + '" class="chip' + (pestanaActiva === t.id ? " activo" : "") + '">' + esc(t.label) + "</a>";
      }).join("") + "</nav></div>";

    return header + chips;
  }

  function renderTarjetaEquipo(equipo, tienda) {
    var hex = (equipo.fotos && equipo.fotos[0] && equipo.fotos[0].tono) || ProtoDatos.obtenerColorHex(equipo.color);
    var etiqueta = equipo.estado === "reservado"
      ? '<span class="etiqueta posicion-tarjeta">Reservado</span>'
      : "";
    return '<a class="tarjeta-equipo" href="publico-detalle.html?id=' + encodeURIComponent(equipo.id) + '">' +
      etiqueta +
      '<p class="tarjeta-equipo-titulo">' + esc(equipo.modelo) + "</p>" +
      '<div class="tarjeta-equipo-meta">' +
      "<span>" + icono("bateria", 13) + esc(equipo.bateria) + "%</span>" +
      "<span>" + icono("chip", 13) + esc(ProtoDatos.formatearCapacidad(equipo.capacidadGb)) + "</span>" +
      "</div>" +
      '<div class="foto-iphone" style="--iphone-color:' + esc(hex) + ';" role="img" aria-label="' + esc(equipo.modelo + " " + equipo.color) + '"></div>' +
      '<div class="pildora-precio">' + esc(ProtoDatos.formatearPrecio(equipo.precioUsd, tienda)) + "</div>" +
      "</a>";
  }

  function renderEsqueletosGrilla(cantidad) {
    var n = cantidad || 8;
    var out = "";
    for (var i = 0; i < n; i++) {
      out += '<div class="tarjeta-equipo" aria-hidden="true">' +
        '<div class="esqueleto" style="height:14px;width:72%;"></div>' +
        '<div class="esqueleto" style="height:11px;width:54%;"></div>' +
        '<div class="esqueleto" style="height:132px;width:82px;border-radius:16px;margin:6px 0 8px;"></div>' +
        '<div class="esqueleto" style="height:34px;width:100%;border-radius:9999px;"></div>' +
        "</div>";
    }
    return '<div class="grilla-equipos">' + out + "</div>";
  }

  var temporizadorAviso = null;
  function mostrarAviso(mensaje) {
    var anterior = document.querySelector(".aviso-toast");
    if (anterior) anterior.remove();
    if (temporizadorAviso) clearTimeout(temporizadorAviso);

    var div = document.createElement("div");
    div.className = "aviso-toast";
    div.setAttribute("role", "status");
    div.textContent = mensaje;
    document.body.appendChild(div);

    temporizadorAviso = setTimeout(function () {
      div.remove();
    }, 2600);
  }

  function leerParametro(nombre) {
    try {
      var params = new URLSearchParams(window.location.search);
      return params.get(nombre) || "";
    } catch (_err) {
      return "";
    }
  }

  global.ProtoUI = {
    PANTALLAS: PANTALLAS,
    esc: esc,
    icono: icono,
    iniciales: iniciales,
    textoContrastado: textoContrastado,
    resolverTema: resolverTema,
    aplicarTemaYColores: aplicarTemaYColores,
    alternarTema: alternarTema,
    renderBarraProto: renderBarraProto,
    enlazarBarraProto: enlazarBarraProto,
    renderLogo: renderLogo,
    renderEncabezadoPublico: renderEncabezadoPublico,
    renderBarraInferior: renderBarraInferior,
    renderEncabezadoPanel: renderEncabezadoPanel,
    renderTarjetaEquipo: renderTarjetaEquipo,
    renderEsqueletosGrilla: renderEsqueletosGrilla,
    mostrarAviso: mostrarAviso,
    leerParametro: leerParametro
  };
})(window);
