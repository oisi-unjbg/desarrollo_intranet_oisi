var InitApp = function () {
    var table = {
        object: null,
        options: {
            ajax: {
                url: "/admin/ficha-evaluacion/get".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val();               
                }
            },
            columns: [
                {
                    data: "name",
                    title: "Nombre"
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    //width: "150px",
                    render: function (data) {
                        var template = "";
                        var answerUrl = `/admin/reporte-ficha-socioeconomica/respuestas/${data.id}`.proto().parseURL();
                        template = `<a class="btn btn-primary btn-sm m-btn m-btn--icon" href="${answerUrl}"><span><i class=\"la la-list\"></i><span> Ver respuestas </span></span></a>`;

                        return template;
                    }
                }
            ]
        },
        reload: function () {
            this.object.ajax.reload();
        },
        init: function () {
            this.object = $("#data-table").DataTable(this.options);
            $("#search").doneTyping(function () {
                table.reload();
            });
        }       
    };
    
    return {
        init: function () {
            table.init();
            
        }
    };
}();

$(function () {
    InitApp.init();
});