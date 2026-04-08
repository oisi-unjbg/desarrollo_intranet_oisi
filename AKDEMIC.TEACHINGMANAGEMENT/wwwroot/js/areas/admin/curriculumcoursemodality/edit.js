var InitApp = function () {

    var datatable = {
        courses: {
            object: null,
            options: {
                filter: true,
                ajax: {
                    url: `/admin/modalidad-cursos/detalle/${$("#CurriculumId").val()}/cursos/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#TermId").val();
                    }
                },
                serverSide: false,
                columns: [
                    {
                        title: "Ciclo",
                        orderable: false,
                        data: "year"
                    },
                    {
                        title: "Código",
                        orderable: false,
                        data: "code"
                    },
                    {
                        title: "Curso",
                        orderable: false,
                        data: "course"
                    },
                    {
                        title: "Programa Academico",
                        orderable: false,
                        data: "academicProgram"
                    },
                    {
                        title: "Cred.",
                        orderable: false,
                        data: "credits"
                    },
                    {
                        title: "Docente(s)",
                        orderable: false,
                        data: "teachers",
                        render: function (data) {
                            if (data === null || data === "") {
                                return `<label class="m--font-danger">Sin docente</label>`;
                            }

                            return data;
                        }
                    },
                    {
                        title: "Modalidad",
                        orderable: false,
                        data: null,
                        render: function (data, type, row, meta) {
                            if (type === 'display') {
                                var options = "";

                                if (data.modality === 1) options = options + `<option value="1" selected="selected">Presencial</option>`;
                                else options = options + `<option value="1">Presencial</option>`;

                                if (data.modality === 2) options = options + `<option value="2" selected="selected">Semi-Presencial</option>`;
                                else options = options + `<option value="2">Semi-Presencial</option>`;

                                if (data.modality === 3) options = options + `<option value="3" selected="selected">Virtual</option>`;
                                else options = options + `<option value="3">Virtual</option>`;

                                return `<input name="Courses[${meta.row}].Id" value="${data.id}" hidden/><select class="" name="Courses[${meta.row}].Modality">${options}</select>`;
                            }
                            return data.modality;
                        }
                    }
                ],
                rowGroup: {
                    dataSrc: "year"
                },
                columnDefs: [{
                    targets: [0],
                    visible: false
                }],
                paging: false,
                createdRow: function (row, data, dataIndex) {
                    if (data.isElective) {
                        $(row).addClass('m--font-info');
                    }
                },
                dom: 'Bfrtip',
                buttons: [{
                    text: 'Reporte PDF',
                    action: function () {
                        var url = `/admin/modalidad-cursos/detalle/${$("#CurriculumId").val()}/pdf`.proto().parseURL();
                        var termid = $("#term-select").val();
                        console.log(termid);

                        //location.href = url + `?termId=${termid}`;
                        window.open(url + `?termId=${termid}`);
                        //$.fileDownload(url,
                        //    {
                        //        httpMethod: 'GET',
                        //        data: {
                        //            termId: termid
                        //        },
                        //        successCallback: function () {
                        //            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        //        },
                        //        failCallback: function (responseHtml, url) {
                        //            console.log(responseHtml);
                        //            console.log(url);
                        //            alert('Falló la descarga del archivo!');
                        //        }
                        //    }
                        //);
                        //    .done(function () {
                        //    console.log("entro");
                        //})
                        //    .fail(function (e) { console.log(e); alert('Falló la descarga del archivo!'); })

                        //    .always(function () {
                        //        console.log("always");
                        //    });
                    }
                }]
            },
            init: function () {
                this.object = $("#courses-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.modality.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).then(function (data) {
                    $("#term-select").select2({
                        data: data.items
                    });

                    if (data.selected) {
                        $("#term-select").val(data.selected).trigger("change");
                    }

                    datatable.courses.init();

                    $("#term-select").on("change", function () {
                        datatable.courses.reload();
                    });
                });
            }
        },
        modality: {
            init: function () {
                //$.ajax({
                //    url: "/periodos/get".proto().parseURL()
                //}).then(function (data) {
                //    $("#term-select").select2({
                //        data: data.items
                //    });

                //    if (data.selected) {
                //        $("#term-select").val(data.selected).trigger("change");
                //    }

                //    datatable.courses.init();

                //    $("#term-select").on("change", function () {
                //        datatable.courses.reload();
                //    });
                //});

                $("#modalitySelect").on("change", function () {
                    var value = $("#modalitySelect").val();

                    if (value == -1) datatable.courses.object.columns(6).search("").draw();
                    else datatable.courses.object.columns(6).search(value).draw();
                });
            }
        }
    }

    var form = {
        course: {
            object: $("#modality-form").validate({
                submitHandler: function (e) {
                    mApp.block(".m-content");

                    datatable.courses.object.columns(6).search("").draw();
                    $("#modalitySelect").val(-1).trigger("change");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        form.course.events.success();
                    }).fail(function (error) {
                        form.course.events.fail(error);
                    }).always(function () {
                        mApp.unblock(".m-content");
                    });
                }
            }),
            events: {
                success: function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                    datatable.courses.reload();
                },
                fail: function (e) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                }
            }
        }
    };

    return {
        init: function () {
            select2.init();
        }
    };
}();

$(function () {
    InitApp.init();
});