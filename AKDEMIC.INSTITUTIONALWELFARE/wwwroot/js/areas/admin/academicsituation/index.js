var AcademicSituation = function () {
    var studentDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        pageLength: 50,
        ajax: {
            url: "/admin/situacion-academica/get".proto().parseURL(),
            data: function (d) {
                d.fid = $(".select2-faculties").val();
                d.cid = $(".select2-careers").val();
                d.tid = $(".select2-terms").val();
                d.academicOrder = $(".select2-orders").val();
                d.searchValue = $("#search").val();
            }
        },
        columns: [
            { title: "Nombre y Apellidos", data: "name" },
            { title: "Dni", data: "dni" },
            { title: "Carrera", data: "career" },
            { title: "Órden de Mérito", data: "lastOrder" },
            { title: "Promedio Ponderado", data: "lastGrade" },
            {
                title: "Clasificación",
                data: null,
                render: function (data, type, row) {
                    if (row.lastMeritOrder !== null && row.lastMeritOrder > 1) {
                        var order = {
                            0: {
                                text: _app.constants.academicOrder.none.text,
                                value: _app.constants.academicOrder.none.value,
                                class: "m-badge--info"
                            },
                            1: {
                                text: _app.constants.academicOrder.none.text,
                                value: _app.constants.academicOrder.none.value,
                                class: "m-badge--info"
                            },
                            2: {
                                text: _app.constants.academicOrder.upperThird.text,
                                value: _app.constants.academicOrder.upperThird.value,
                                class: "m-badge--metal"
                            },
                            3: {
                                text: _app.constants.academicOrder.upperFifth.text,
                                value: _app.constants.academicOrder.upperFifth.value,
                                class: "m-badge--accent"
                            },
                            4: {
                                text: _app.constants.academicOrder.upperTenth.text,
                                value: _app.constants.academicOrder.upperTenth.value,
                                class: "m-badge--focus"
                            },
                            5: {
                                text: _app.constants.academicOrder.upperHalf.text,
                                value: _app.constants.academicOrder.upperHalf.value,
                                class: "m-badge--warning"
                            }
                        };

                        return "<span class='m-badge " +
                            order[row.lastMeritOrder].class +
                            " m-badge--wide'>" +
                            order[row.lastMeritOrder].text +
                            "</span>";
                    } else {
                        return "Ninguno";
                    }
                }
            },
            { title: "Créditos Aprobados", data: "approvedCredits" }
        ]
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.faculties.init();
            this.careers.init();
            this.orders.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $(".select2-terms").select2({
                        data: data.items
                    });
                    $(".select2-terms").on("change", function (e) {
                        datatable.init();
                    });
                    if (data.selected !== null) {
                        $(".select2-terms").val(data.selected).trigger("change");
                    }
                });
            }
        },
        faculties: {
            init: function () {
                $.ajax({
                    url: "/facultades/get"
                }).done(function (result) {

                    result.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(".select2-faculties").select2({
                        data: result.items
                    });

                    $(".select2-faculties").on("change", function () {
                        var facultyId = $(".select2-faculties").val();

                        if (facultyId === _app.constants.guid.empty) {
                            $(".select2-careers").empty();

                            $(".select2-careers").select2({
                                placeholder: "Seleccione una facultad",
                                disabled: true
                            });
                        } else {
                            select2.careers.load(facultyId);
                        }
                        datatable.init();
                    });
                });
            }
        },
        careers: {
            init: function () {

                $(".select2-careers").select2({
                    placeholder: "Seleccione una facultad",
                    disabled: true
                });

                $(".select2-careers").on("change", function () {
                    datatable.init();
                });
            },
            load: function (facultyId) {
                $(".select2-careers").empty();
                $.ajax({
                    url: `/carreras/get?fid=${facultyId}`.proto().parseURL()
                }).done(function (result) {

                    result.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(".select2-careers").select2({
                        data: result.items,
                        placeholder: "Seleccione una carrera",
                        disabled: false
                    });
                });
            }
        },
        orders: {
            init: function () {
                $(".select2-orders").select2().on("change", function () {
                    datatable.init();
                });
            }
        }
    };

    var datatable = {
        init: function () {
            if (studentDatatable === null) {
                studentDatatable = $(".students-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                studentDatatable.ajax.reload();
            }
        }
    };

    var events = {
        onDownloadExcel: function () {
            $("#download_excel").on("click", function () {
                var url = `/admin/situacion-academica/reporte-excel?termId=${$(".select2-terms").val()}` +
                    `&facultyId=${$(".select2-faculties").val()}&careerId=${$(".select2-careers").val()}&academicOrder=${$(".select2-orders").val()}`;
                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload(url, {
                    httpMethod: 'GET', successCallback: function () {
                        $btn.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
            });
        },
        init: function () {
            this.onDownloadExcel();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                studentDatatable.ajax.reload();
            });
        }
    };

    return {
        init: function () {
            select2.init();
            search.init();
            events.init();
        }
    };
}();

$(function () {
    AcademicSituation.init();
});