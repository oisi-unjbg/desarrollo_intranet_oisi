var postulations = function () {
    var load = function () {
        $.ajax({
            url: ("/alumno/ofertas-laborales/mis-postulaciones/get").proto().parseURL(),
            type: "GET",
            success: function (result) {
                var html = "";

                if (result.length === 0)
                {
                    html += `<h5 style="text-align:center;width:100%;">No se encontraron registros</h5>`;
                }

                for (var i = 0; i < result.length; i++) {
                    html += `<div class="col-xl-4 col-lg-6 col-md-12 col-sm-12 box-tamano">`;
                    html += `    <div class="box-oferta">`;
                    html += `        <div class="btn btn-primary status">${result[i].status}</div>`;
                    html += `        <div class="box-oferta-datos">`;
                    html += `            <div class="pull-right padding-top-5">`;
                    html += `                <div class="company-avatar jobapp">`;
                    if (result[i].image == null)
                        html += `                <img src="/images/demo/company.jpg" draggable="false">`;
                    else
                        html += `                <img src="/imagenes/${result[i].image}" draggable="false">`;
                    html += `                </div>`;
                    html += `            </div>`;
                    html += `            <div class="info">${result[i].company}</div>`;
                    html += `            <div class="info" style="font-size: 10px;font-weight: bold;">${result[i].sector}</div>`;
                    html += `            <div class="info">${result[i].description}</div>`;
                    html += `        </div>`;
                    html += `        <hr>`;
                    html += `        <div class="box-oferta-datos">`;
                    html += `            <div class="info">`;
                    html += `                <i class="la la-map-marker"></i>&emsp;${result[i].area}`;
                    html += `            </div>`;
                    html += `            <div class="info">`;
                    html += `                <i class="la la-briefcase"></i>&emsp;${result[i].type}`;
                    html += `            </div>`;
                    html += `        </div>`;
                    if (result[i].time >= 0)
                        html += `    <div class="btn btn-primary days">${result[i].time} DÍA(S) PARA CIERRE</div>`;
                    else
                        html += `    <div class="btn btn-primary days">FINALIZADO HACE ${result[i].time * -1} DÍA(S)</div>`;
                    html += `        <a href="/alumno/ofertas-laborales/detalle/${result[i].id}" class="btn btn-default">VER MÁS &gt;&gt;</a>`;
                    html += `    </div>`;
                    html += `</div>`;
                }
                $("#postulations").html(html);
            },
            error: function (error) {
                toastr.error(error.responseText, _app.constants.toastr.title.error);
            }
        });
    };

    return {
        init: function () {
            load();
        }
    }
}();

$(function () {
    postulations.init();
});