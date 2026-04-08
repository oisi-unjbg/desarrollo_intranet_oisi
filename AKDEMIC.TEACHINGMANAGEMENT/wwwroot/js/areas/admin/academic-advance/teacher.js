var course = function () {
    var datatable = {
        teacher: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/avance-academico/teachers/get",
                    type: "GET",
                    data: function (data) {
                        data.academicDepartmentId = $("#select2-academic-department").val();
                        data.searchvalue = $("#search").val();
                        data.termId = $(".select2-terms").val();
                    }
                },
                columns: [
                    {
                        data: "fullName",
                        title: "Docente",
                        orderable: false
                    },
                    {
                        data: "dni",
                        title: "DNI",
                        orderable: false
                    },
                    {
                        data: "userName",
                        title: "Usuario",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/admin/avance-academico/teacher/${row.id}/sections" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Detalles</span></span></a>`;
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.teacher.object.ajax.reload();
            },
            init: function () {
                this.options.order = [["1", "asc"]];
                this.object = $("#ajax_data").DataTable(this.options);
            }
        },
        init: function () {
            this.teacher.init();
        }
    };

    var select = {
        academicDepartment: {
            load: function () {
                $.ajax({
                    url: "/get-departamentos-academicos/v2".proto().parseURL()
                }).done(function (result) {
                    result.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#select2-academic-department").select2({
                        data: result
                    });
                });
            },
            onChange: function () {
                $("#select2-academic-department").on("change", function () {
                    datatable.teacher.reload();
                });
            },
            init: function () {
                this.onChange();
                this.load();
            }
        },
        term: {
            load: function () {
                $.ajax({
                    url: (`/periodos/get`).proto().parseURL()
                }).done(function (data) {
                    $(".select2-terms").select2({
                        placeholder: "Seleccione un periodo académico",
                        data: data.items,
                        disabled: false
                    });

                    $(".select2-terms").val(data.selected).trigger("change");
                    select.term.onChange();
                });

            },
            onChange: function () {
                $(".select2-terms").on("change", function () {
                    datatable.teacher.reload();
                });
            },
            init: function () {
                this.load();
            },
        },
        init: function () {
            this.academicDepartment.init();
            this.term.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.teacher.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    var other = {
        init: function () {
            $(".download-report").click(function () {
                var that = $(this);
                that.attr("disabled", "disabled");
                var url = "";
                var academicDeparmtentId = $("#select2-academic-department").val();

                if (academicDeparmtentId != null) {
                    url = `/admin/avance-academico/teachers/reporte?academicDepartmentId=${academicDeparmtentId}`.proto().parseURL();
                } else {
                    url = `/admin/avance-academico/teachers/reporte`.proto().parseURL();
                }

                $.fileDownload(url,
                    {
                        httpMethod: 'GET',
                        successCallback: function () {
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                            that.removeAttr("disabled");
                        }
                    }
                ).done(function () {
                    that.removeAttr("disabled");
                })
                    .fail(function () { alert('File download failed!'); })
                    .always(function () {
                        console.log("always");
                    });
            });
        }
    };

    return {
        init: function () {
            select.init();
            other.init();
            datatable.init();
            events.init();
        }
    };
}();

$(function () {
    course.init();
});