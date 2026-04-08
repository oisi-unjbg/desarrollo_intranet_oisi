var InitApp = function () {

    var datatable = {
        report: {
            object: null,
            options: {
                responsive: true,
                processing: true,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: true,
                pageLength: 50,
                ordering: true,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                language: {
                    "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                    "lengthMenu": "",
                    "infoEmpty": "",
                    "zeroRecords": "No existen registros",
                    "info": "",
                    "infoFiltered": "_MAX_ / _TOTAL_",
                    "paginate": {
                        "next": ">>",
                        "previous": "<<"
                    }
                },
                ajax: {
                    url: "/administrador/ejecucion-financiera/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON"
                },
                columns: [
                    {
                        title: "Reporte",
                        data: "name"
                    },
                    {
                        title: "F. Creación",
                        data: "date"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var url = `/administrador/ejecucion-financiera/editar/${data.id}`.proto().parseURL();

                            return `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon btn-centers" title=""><i class="la la-edit"></i> Editar</a>`
                                + ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="${data.id}"><i class="la la-trash"></i></button>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table")
                     .on("click", ".delete", function () {
                         var id = $(this).data("id");

                         swal({
                             title: "¿Está seguro?",
                             text: "Se eliminará el reporte seleccionado",
                             type: "warning",
                             showCancelButton: true,
                             confirmButtonText: "Si",
                             confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                             cancelButtonText: "Cancelar"
                         }).then(function (result) {
                             if (result.value) {
                                 $.ajax({
                                     url: "/administrador/ejecucion-financiera/eliminar".proto().parseURL(),
                                     type: "POST",
                                     data: {
                                         id: id
                                     },
                                     success: function () {
                                         datatable.report.reload();
                                         toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                     },
                                     error: function () {
                                         toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                     }
                                 });
                             }
                         });
                     });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        init: function () {
            $("#createForm").validate({
                submitHandler: function (e) {
                    $("#btnCreate").addLoader();
                    e.submit();
                }
            });
            $("#createModal").on("hidden.bs.modal",
                function (e) {
                    $("#createForm").validate().resetForm();;
                });
        }
    };

    return {
        init: function () {
            datatable.report.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});