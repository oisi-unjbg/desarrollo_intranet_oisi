var InitApp = function () {
    var private = {
        objects: {}
    };
    var table = {        
        options: {
            ajax: {
                url: "/admin/ficha-evaluacion/listado-estudiantes-detalle".proto().parseURL(),
                type: "GET",
                data: function (data) {
                    delete data.columns;
                    data.search = $("#search").val();
                    data.recordId = $("#recordId").val();
                    data.termId = $("#select-term").val();
                    
                }
            },
            columns: [
                {
                    data: "fullName",
                    title: "Estudiante"
                },
                {
                    data: "userName",
                    title: "Código"
                },
                {
                    data: "sum",
                    title: "Puntaje"
                },
                {
                    data: null,
                    title: "Opciones",
                    orderable: false,
                    render: function (data) {
                        var template = "";
                        //template += `<button  data-id='${data.studentId}' class="btn btn-brand btn-sm m-btn btn-download"><i class=\"la la-download\"></i></button> `;
                        template += `<button data-id='${data.studentId}' data-recordid = '${$("#recordId").val()}' class="btn btn-info btn-sm m-btn btn-detail"><i class=\"la la-eye\"></i></button> `;
                        template += `<button data-id='${data.studentId}' class="btn btn-primary btn-sm m-btn btn-download-2"><i class=\"la la-download\"></i></button> `;           
                        return template;
                    }
                }                             
            ]
        },
        reload: function () {
            this.object.ajax.reload();
        },
        init: function () {
            //$("#search").doneTyping(function () {
            //    private.objects["tbl-data"].draw();
            //});
            private.objects["datatable"] = $("#data-table").DataTable(this.options);
            private.objects["datatable"].on("click", ".btn-download",
                function () {
                    var btn = $(this);
                    btn.addLoader();
                    var studentId = $(this).data("id");
                    $.fileDownload(`/admin/ficha-evaluacion/descargar-pdf/${$("#recordId").val()}/${studentId}`.proto().parseURL())
                        .done(function () {
                            btn.removeLoader();
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        })
                        .fail(function (e) {
                            btn.removeLoader();
                            var response = decodeHTMLEntities(e);
                            toastr.error(response, "Error");
                        });
                });
            private.objects["datatable"].on("click", ".btn-download-2",
                function () {
                    var btn = $(this);
                    btn.addLoader();
                    var studentId = $(this).data("id");
                    $.fileDownload(`/admin/ficha-evaluacion/descargar-pdf-detalle/${$("#recordId").val()}/${studentId}/${$("#select-term").val()}`.proto().parseURL())
                        .done(function () {
                            btn.removeLoader();
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        })
                        .fail(function (e) {
                            btn.removeLoader();
                            var response = decodeHTMLEntities(e);
                            toastr.error(response, "Error");
                        });
                });
            private.objects["datatable"].on("click", ".btn-detail",
                function () {                  
                    var studentId = $(this).data("id");
                    var recordId = $(this).data("recordid");
                    window.location.href = `/admin/ficha-evaluacion/${recordId}/${studentId}/${$("#select-term").val()}/listados-de-estudiantes/detalle`;
                   
                });
            $("#select-term").on('change', function () {
                private.objects["datatable"].draw();
            });
            $("#search").doneTyping(function () {
                private.objects["datatable"].draw();
            });
            
        },
    }; 

    var select = {
        init: function () {
            $.ajax({
                type: 'GET',
                url: '/periodos/get',
                success: function (data) {
                    if (data.selected != null) {
                        $("#select-term").select2({
                            data: data.items
                        }).val(data.selected).trigger('change');
                    } else {

                        $("#select-term").select2({
                            data: data.items
                        });
                    }

                }
            }).done(function () {
                table.init();
            });
        }
    };
    return {
        init: function () {
            select.init();      
        }
    };
}();

$(function () {
    InitApp.init();
});