var InitApp = function () {

    //var procurementOfficeValidate = function () {
    //    $("#edit-procurements-office-form").validate({
    //        submitHandler: function (form) {
    //            $(form).find('button[type=submit]').addLoader();
    //            $.ajax({
    //                type: "POST",
    //                url: `/admin/ordenes/cambiar-estado`.proto().parseURL(),
    //                data: $(form).serialize(),
    //                success: function () {
    //                    datatable.orders.object.ajax.reload();
    //                    $("#detail_modal_procurements_office").modal('hide');
    //                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
    //                },
    //                error: function () {
    //                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
    //                },
    //                complete: function () {
    //                    $(form).find('button[type=submit]').removeLoader();
    //                }
    //            });
    //        }


    //    });
    //};

    //var events = function () {
    //    datatable.orders.object.on("click", ".procurement-office",
    //        function () {
    //            var id = $(this).data('id');
    //            $.ajax({
    //                type: 'GET',
    //                url: `/admin/ordenes/obtener-orden/${id}`.proto().parseURL(),
    //            }).done(function (data) {
    //                $("#edit-procurements-office-form input[id='dmpId']").val(data.id);
    //                $("#edit-procurements-office-form select[id='dmpStatusOrder']").val(data.status);
    //                $("#detail_modal_procurements_office").modal('show');
    //            });


    //        });
    //};

    var datatable = {
        orders: {
            object: null,
            options: {
                dom: 'Bfrtip',
                buttons: [
                    {
                        extend: "csv",
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        },
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-quote-right'></i><span>CSV</span>",
                        titleAttr: "CSV",
                        footer: true
                    },
                    {
                        extend: "excel",
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        },
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
                        titleAttr: "Excel",
                        footer: true
                    },
                    {
                        extend: "pdf",
                        exportOptions: {
                            columns: [0, 1, 2, 3, 4]
                        },
                        className: "btn m-btn m-btn--icon",
                        text: "<i class='la la-file-pdf-o'></i><span>Pdf</span>",
                        titleAttr: "Pdf",
                        footer: true
                    }
                ],
                columnDefs: [
                    { "orderable": false, "targets": [1] }
                ],
                ajax: {
                    type: "GET",
                    dataType: "JSON",
                    url: `/admin/ordenes/listar/get`.proto().parseURL(),
                    data: function (data) {
                        data.searchValue = $("#search").val().toUpperCase();
                        if ($("#FilterUit").length) {
                            data.filterValue = $("#FilterUit").val();
                        }
                    },
                },
                columns: [
                    {
                        title: "Código",
                        data: "code",
                        orderable: false
                    },
                    {
                        title: "Titulo",
                        data: "title",
                        orderable: false
                    },
                    {
                        title: "Estado",
                        data: "status",
                        orderable: false
                    },
                    {
                        title: "Item",
                        data: "item",
                        orderable: false
                    },
                    {
                        title: "Descripción",
                        data: "description",
                        orderable: false
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var editUrl = `/admin/ordenes/${data.id}/editar`.proto().parseURL();
                            var detailUrl = `/admin/ordenes/${data.id}/detalle`.proto().parseURL();

                            var template = "";
                            if (data.statusId === _app.constants.orders.status.running.value) {
                                //Edit
                                //
                                //    template += `<button type="button" class="btn btn-primary btn-sm procurement-office" data-id="${data.id}" > <i class="flaticon-share"></i> </button> `;
                                //}                 
                                if (data.userRequirementIndex === 4) {
                                    template += `<a href="${editUrl}" `;
                                    template += "class='btn btn-info ";
                                    template += "m-btn btn-sm m-btn--icon btn-edit' ";
                                    template += " data-id='" + data.id + "'>";
                                    template += "<span><i class='flaticon-edit-1'></i></span></a> ";
                                }
                    
                            }
                            //Detail
                            template += `<a href="${detailUrl}"  `;
                            template += "class='btn btn-secondary ";
                            template += "m-btn btn-sm m-btn--icon btn-detail' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='flaticon-eye'></i></span></a> ";
                            return template;
                        }
                    }
                ]
               },
               init: function () {
                   datatable.orders.object = $("#data-table").DataTable(datatable.orders.options);
                   //events();
               }
                
        }
    }
    //var datatable = {
    //    orders: {
    //        object: null,
    //        options: getSimpleDataTableConfiguration({
    //            url: `/admin/ordenes/listar/get`.proto().parseURL(),
    //            data: function (data) {
    //                data.searchValue = $("#search").val().toUpperCase();
    //                if ($("#FilterUit").length) {
    //                    data.filterValue = $("#FilterUit").val();
    //                }
    //            },
    //            dom: 'Bfrtip',
    //            buttons: [
    //                {
    //                    extend: "csv",
    //                    exportOptions: {
    //                        columns: [0, 1, 2, 3, 4]
    //                    },
    //                    className: "btn m-btn m-btn--icon",
    //                    text: "<i class='la la-quote-right'></i><span>CSV</span>",
    //                    orientation: 'landscape',
    //                    titleAttr: "CSV"
    //                },
    //                {
    //                    extend: "excel",
    //                    exportOptions: {
    //                        columns: [0, 1, 2, 3, 4]
    //                    },
    //                    className: "btn m-btn m-btn--icon",
    //                    text: "<i class='la la-file-excel-o'></i><span>Excel</span>",
    //                    orientation: 'landscape',
    //                    titleAttr: "Excel"
    //                },
    //                {
    //                    extend: "pdf",
    //                    exportOptions: {
    //                        columns: [0, 1, 2, 3, 4]
    //                    },
    //                    className: "btn m-btn m-btn--icon",
    //                    text: "<i class='la la-file-pdf-o'></i><span>Pdf</span>",
    //                    orientation: 'landscape',
    //                    titleAttr: "Pdf"
    //                }
    //            ],
    //            pageLength: 50,
    //            orderable: [],
    //            columns: [
    //                {
    //                    title: "Código",
    //                    data: "code",
    //                    orderable: false
    //                },
    //                {
    //                    title: "Titulo",
    //                    data: "title",
    //                    orderable: false
    //                },
    //                {
    //                    title: "Estado",
    //                    data: "status",
    //                    orderable: false
    //                },
    //                {
    //                    title: "Item",
    //                    data: "item",
    //                    orderable: false
    //                },
    //                {
    //                    title: "Descripción",
    //                    data: "description",
    //                    orderable: false
    //                },
    //                {
    //                    title: "Opciones",
    //                    data: null,
    //                    render: function (data) {
    //                        var editUrl = `/admin/ordenes/${data.id}/editar`.proto().parseURL();
    //                        var detailUrl = `/admin/ordenes/${data.id}/detalle`.proto().parseURL();

    //                        var template = "";
    //                        if (data.statusId === _app.constants.orders.status.running.value) {
    //                            //Edit
    //                            //
    //                            //    template += `<button type="button" class="btn btn-primary btn-sm procurement-office" data-id="${data.id}" > <i class="flaticon-share"></i> </button> `;
    //                            //}                 
    //                            if (data.userRequirementIndex === 4) {
    //                                template += `<a href="${editUrl}" `;
    //                                template += "class='btn btn-info ";
    //                                template += "m-btn btn-sm m-btn--icon btn-edit' ";
    //                                template += " data-id='" + data.id + "'>";
    //                                template += "<span><i class='flaticon-edit-1'></i></span></a> ";
    //                            }
                                
    //                        }
    //                        //Detail
    //                        template += `<a href="${detailUrl}"  `;
    //                        template += "class='btn btn-secondary ";
    //                        template += "m-btn btn-sm m-btn--icon btn-detail' ";
    //                        template += " data-id='" + data.id + "'>";
    //                        template += "<span><i class='flaticon-eye'></i></span></a> ";
    //                        return template;
    //                    }
    //                }
    //            ]
    //        }),
    //        init: function () {
    //            datatable.orders.object = $("#data-table").DataTable(datatable.orders.options);
    //            //events();
    //        }
    //    }
    //};


    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.orders.object.ajax.reload();
            });
        }
    };

    var select = {
        filter: {
            init: function () {
                $("#FilterUit").select2({

                });

                $("#FilterUit").on('change', function () {
                    datatable.orders.object.ajax.reload();

                })
            }
        },
    };
    
    return {
        init: function () {
            datatable.orders.init();
            search.init();
            select.filter.init();
            //procurementOfficeValidate();
        }
    };
}();


$(function () {
    InitApp.init();
});