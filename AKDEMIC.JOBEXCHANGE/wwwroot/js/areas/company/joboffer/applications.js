var InitApp = function () {

    var datatable = {
        applications: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/empresa/ofertas-laborales/postulantes/get`.proto().parseURL(),
                data: function (data) {
                    data.id = $("#joboffer").val();
                    data.searchValue = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Alumno",
                        data: "name"
                    },
                    {
                        title: "Carrera",
                        data: "career"
                    },
                    {
                        title: "Perfil",
                        data: null,
                        orderable: false,
                        render: function (data) {                           

                            var url = `/detalle-perfil/${data.studentId}`.proto().parseURL();

                            return `<a href="${url}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only" target="_blank"><i class="la la-eye"></i></a>`;
                        }
                    },
                    //{
                    //    title: "Ciclo",
                    //    data: "year"
                    //},
                    {
                        title: "Obs.",
                        orderable: false,
                        data: "meritType"
                    },
                    {
                        title: "CV",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            if (data.hascv) {
                                return `<a href="/documentos/${data.cv}" class="btn btn-primary btn-sm m-btn m-btn--icon m-btn--icon-only" download><i class="la la-download"></i></a>`;
                            } else {
                                return `-`;
                            }
                            
                        }
                    },
                    {
                        title: "Estado",
                        data: "status",
                        orderable: false
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            switch (data.statusType) {
                                case 1:
                                    return `<button data-id="${data.id}" data-offer="${data.jobOfferId}" class="btn btn-success btn-sm m-btn m-btn--icon m-btn--icon-only m-btn--pill approve"><i class="la la-check"></i></button> ` +
                                        `<button data-id="${data.id}" data-offer="${data.jobOfferId}" class="btn btn-danger btn-sm m-btn m-btn--icon m-btn--icon-only m-btn--pill deny"><i class="la la-remove"></i></button> `;                                    
                                default:
                                    return '';
                            }                           
                            
                        }
                    }
                ]
            }),
            init: function () {
                datatable.applications.object = $("#applications-table").DataTable(datatable.applications.options);

                $("#applications-table").on('click', '.approve', function () {
                    var data = $(this).data('id');
                    var dataOffer = $(this).data('offer');
                    var btn = $(this);
                    btn.addLoader();
                    $.ajax({
                        url: "/empresa/ofertas-laborales/postulantes/aprobar".proto().parseURL(),
                        type: "POST",
                        data: {
                            id: data,
                            offerId: dataOffer
                        },
                        success: function () {
                            btn.removeLoader();
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.applications.load();
                        },
                        error: function (e) {
                            btn.removeLoader();
                            if (e.responseText !== null && e.responseText !== "") {
                                toastr.error(e.responseText, _app.constants.toastr.title.error);
                            }
                            else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        }
                    });
                });

                $("#applications-table").on('click', '.deny', function () {
                    var data = $(this).data('id');
                    var dataOffer = $(this).data('offer');

                    $.ajax({
                        url: "/empresa/ofertas-laborales/postulantes/denegar".proto().parseURL(),
                        type: "POST",
                        data: {
                            id: data,
                            offerId: dataOffer
                        },
                        success: function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            datatable.applications.load();
                        },
                        error: function (e) {
                            if (e.responseText !== null && e.responseText !== "") {
                                toastr.error(e.responseText, _app.constants.toastr.title.error);
                            }
                            else {
                                toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                            }
                        }
                    });
                });
            },
            load: function () {
                if (datatable.applications.object === null) {
                    $("#info-message").remove();
                    $("#searchContainer").css("display","block")
                    this.init();
                } else {

                    datatable.applications.object.ajax.reload();
                }
            }
        }
    };

    var functions = {
        loadApplications: function (btn) {
            var id = $(btn).data("id");

            $("#joboffer").val(id);

            $("#joboffer-position").html(" - " + $(btn).data("offer"));

            $(".m-nav__link").removeClass("job-selected");

            $(btn).addClass("job-selected");

            datatable.applications.load();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.applications.object.ajax.reload();
            });
        }
    };

    return {
        init: function () {
            //select.init();
            search.init();
        },
        loadData: function (btn) {
            functions.loadApplications(btn);
        },
        reload: function () {
            datatable.applications.load();
        }
    };
}();

$(function () {
    InitApp.init();
});