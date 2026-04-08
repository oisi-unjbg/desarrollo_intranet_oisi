var Companies = function () {

    var id = window.location.pathname.split("/").slice(-1)[0];

    var load = function () {
        $.ajax({
            url: (`/directorio-de-empresas/detalle/${id}/get`).proto().parseURL(),
            type: "GET",
            success: function (result) {
                {
                    if (result.image != null)
                    $("#picture").attr("src", `/imagenes/${result.image}`);
                    $("#picture").show();
                    $("#name").text(result.name);
                    $("#area").text(result.area);
                    $("#description").text(result.description);

                    $("#number").html(`<i class="la la-phone"></i>&ensp;${result.number}`);
                    $("#ruc").html(`<i class="la la-group"></i>&ensp;${result.ruc}`);
                    $("#date").html(`<i class="la la-birthday-cake"></i>&ensp;${result.year}`);
                    $("#size").html(`<i class="la la-group"></i>&ensp;${result.size}`);

                    var html = "";
                    for (var i = 0; i < result.companies.length; i++) {
                        html += `<div class="col-xl-4 col-lg-6 col-md-12 col-sm-12 box-tamano">`;
                        html += `    <div class="box-reporte">`;
                        if (result.companies[i].image == null)
                            html += `    <img src="/images/demo/company.jpg" style="height: 120px;" draggable="false">`;
                        else
                            html += `    <img src="${result.companies[i].image}" style="height: 120px;" draggable="false">`;
                        html += `        <div class="box-oferta-datos">`;
                        html += `            <div class="description" style="text-align:center;">${result.companies[i].name}</div>`;
                        html += `            <div class="description" style="text-align:center;">${result.companies[i].sector}</div>`;
                        html += `            <hr class="hr-box-reporte">`;
                        html += `            <div class="description"><i class="flaticon-users"></i>&emsp;${result.companies[i].size}</div>`;
                        html += `            <div class="description">`;
                        html += `                <i class="la la-toggle-right"></i>&emsp;${result.companies[i].description}`;
                        html += `            </div>`;
                        html += `        </div>`;
                        html += `        <a href="/directorio-de-empresas/detalle/${result.companies[i].id}" class="btn btn-default" style="width: 100%;">`;
                        html += `            <i class="icmn-eye padding-right-10"></i>VER MÁS &gt;&gt;`;
                        html += `        </a>`;
                        html += `    </div>`;
                        html += `</div>`;
                    }
                    $("#companies").html(html);
                }
                {
                    var sedes = "";
                    for (var i = 0; i < result.sedes.length; i++) {
                        sedes += `<div class="col-6">`;
                        sedes += `    <span>`;
                        sedes += `        <i class="la la-map-marker"></i>&ensp; ${result.sedes[i].name}`;
                        sedes += `        <br />&emsp;&emsp;${result.sedes[i].location}`;
                        sedes += `        <br />&emsp;&emsp;${result.sedes[i].description}`;
                        sedes += `    </span>`;
                        sedes += `</div>`;
                    }
                    $("#sedes").html(sedes);
                }
                {
                    var channels = "";
                    for (var i = 0; i < result.channelContact.length; i++) {
                        channels += `<span class="col-6">`;
                        channels += `    <i class="la la-envelope"></i>&ensp; ${result.channelContact[i].name}`;
                        channels += `</span>`;
                    }
                    $("#channels").html(channels);
                }
                {
                    var companyImages = ""
                    for (var i = 0; i < result.companyImages.length; i++) {

                        companyImages +=  `<div style="display: inline-block;border:2px solid #acb7bf; margin: 15px 20px 15px 20px; position: relative;">                    
                        <img style="vertical-align: middle;max-width: 120px; max-height: 100px;background-color: #acb7bf;" src="/imagenes/${result.companyImages[i].picture}">
                       </div>`
                        //companyImages += `<span class="col-6">`;
                        //companyImages += `    <i class="la la-envelope"></i>&ensp; ${result.companyImages[i].description}`;
                        //companyImages += `    <i class="la la-envelope">< /i>&ensp; ${}`;
                        //companyImages += `</span>`;
                    }
                    $("#companieImages").html(companyImages);
                }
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
    };
}();

$(function () {
    Companies.init();
});