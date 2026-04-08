var InitApp = function () {
    var private = {
        objects: {}
    };
    var select2 = {
        init: function () {
            this.careers.init();
        },
        careers: {
            init: function () {
                select2.careers.load();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/get").proto().parseURL(),
                    success: function (result) {
                        $("#careers").select2({
                            data: result.items
                        });
                    }
                }).done(function (result) {                   
                   
                    $("#careers").prepend(`<option value=${null} selected='selected'>Todas</option>`);                
                    $("#careers").val(null).trigger('change');
                    $("#careers").on('change', function () {
                        private.objects["tbl-data"].draw();
                    });

                });               


            }
        }
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
        }
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/empresa/alumnos-trabajando/obtener-alumnos-activos-trabajando`.proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.careerId = $("#careers").val();
            }
        },
        columns: [

            { data: "fullName", title: "Nombres Completos" },            
            { data: "career", title: "Escuela Profesional" },
            {
                title: "Ver Perfil",
                data: null,
                orderable: false,
                render: function (data) {

                    var url = `/detalle-perfil/${data.studentId}`.proto().parseURL();
                    return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only" target="_blank"><i class="la la-eye"></i></a>`;
                }
            },
        ]
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);            
        }
    };

    return {
        init: function () {
            select2.init();
            dataTable.init();
            inputs.init();           
            
        }
    };
}();

$(function () {
    InitApp.init();
});