var TeacherTable = function () {
    var datatable;

    var buildPdfUrl = function () {
        var condition = $("#conditions_filter").val();
        var dedication = $("#dedications_filter").val();
        var academicDepartment = $("#academic_department_filter").val();
        var category = $("#category_filter").val();
        var search = $("#search").val();
        var regimeId = $("#regime_filter").val();
        var url = `/admin/docentes/get/pdf?`;

        var params = "";

        if (condition != _app.constants.guid.empty && condition != "" && condition != null) {
            params += insertParam("condicion",condition);
        }

        if (dedication != _app.constants.guid.empty && dedication != "" && dedication != null) {
            params += insertParam("dedicacion",dedication);
        }

        if (academicDepartment != _app.constants.guid.empty && academicDepartment != "" && academicDepartment != null) {
            params += insertParam("academicDepartmentId",academicDepartment);
        }

        if (category != _app.constants.guid.empty && category != "" && category != null) {
            params += insertParam("category",category);
        }

        if (regimeId != _app.constants.guid.empty && regimeId != "" && regimeId != null) {
            params += insertParam("regimeId",regimeId);
        }

        url += params;

        return url;
    }

    function insertParam(key, value) {
        key = encodeURIComponent(key);
        value = encodeURIComponent(value);

        // kvp looks like ['key1=value1', 'key2=value2', ...]
        var kvp = document.location.search.substr(1).split('&');
        let i = 0;

        for (; i < kvp.length; i++) {
            if (kvp[i].startsWith(key + '=')) {
                let pair = kvp[i].split('=');
                pair[1] = value;
                kvp[i] = pair.join('=');
                break;
            }
        }

        if (i >= kvp.length) {
            kvp[kvp.length] = [key, value].join('=');
        }

        // can return this or...
        let params = kvp.join('&');

        // reload page with new params
        return params;
    }

    var buildExcelUrl = function () {
        var condition = $("#conditions_filter").val();
        var dedication = $("#dedications_filter").val();
        var academicDepartment = $("#academic_department_filter").val();
        var category = $("#category_filter").val();
        var search = $("#search").val();
        var regimeId = $("#regime_filter").val();

        var url = `/admin/docentes/get/excel?`;

        var params = "";

        if (condition != _app.constants.guid.empty && condition != "" && condition != null) {
            params += insertParam("condicion", condition);
        }

        if (dedication != _app.constants.guid.empty && dedication != "" && dedication != null) {
            params += insertParam("dedicacion", dedication);
        }

        if (academicDepartment != _app.constants.guid.empty && academicDepartment != "" && academicDepartment != null) {
            params += insertParam("academicDepartmentId", academicDepartment);
        }

        if (category != _app.constants.guid.empty && category != "" && category != null) {
            params += insertParam("category", category);
        }

        if (regimeId != _app.constants.guid.empty && regimeId != "" && regimeId != null) {
            params += insertParam("regimeId", regimeId);
        }

        url += params;

        return url;
    }

    var options = {
        scrollX: true,
        responsive:false,
        ajax: {
            url: `/admin/docentes/get`.proto().parseURL(),
            type: "GET",
            data: function (data) {
                delete data.columns;
                data.regimeId = $("#regime_filter").val();
                data.condition = $("#conditions_filter").val();
                data.dedication = $("#dedications_filter").val();
                data.academicDepartmentId = $("#academic_department_filter").val();
                data.category = $("#category_filter").val();
                data.maxStudyLevel = $("#max_study_level_select").val();

                data.search = $("#search").val();
            }
        },
        columns: [
            {
                data: 'academicDepartment',
                title: 'Dep. Académico',    
                width: 200     
            },
            {
                data: 'fullname',
                title: 'Nombre',
                width: 200     
            },
            {
                data: 'userName',
                title: 'Usuario',
                width: 70
            },
            {
                data: 'email',
                title: 'Email',
                width: 200
            },
            {
                data: 'phoneNumber',
                title: 'Tlf.',
                width: 80
            },
            {
                data: 'condition',
                title: 'Condición',
                width: 120
            },
            {
                data: 'category',
                title: 'Categoría',
                width: 70
            },
            {
                data: 'dedication',
                title: 'Dedicación',
                width: 120
            },
            {
                data:null,
                title: 'Opciones',
                width: 200,
                orderable: false,
                render: function (row) {
                    var tpm = "";
                    tpm += '<button data-id="' + row.id + '" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title="Detalle"><span><i class="la la-eye"></i><span>Detalle</span></span></button> ';

                    if (CanViewPortfolio) {
                        tpm += `<a href="/docente/portafolio/${row.id}" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-archive"></i><span>Portafolio</span></span></a>`;
                    }
                    return tpm;
                }
            }
        ]
    };

    var events = {
        reloadTable: function () {
            datatable.ajax.reload();
        },
        init: function () {
            $("body").on('click', '.btn-edit', function () {
                var aux = $(this);
                var id = aux.data('id');
                location.href = '/admin/docentes/detalles/' + id;
            });

            $("body").on('click', '.btn-delete', function () {
                var id = $(this).data('id');
                swal({
                    title: '¿Está seguro?',
                    text: "El docente será eliminado",
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Sí, eliminarlo',
                    confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                    cancelButtonText: 'Cancelar',
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: "/admin/docentes/eliminar/post",
                                type: "POST",
                                data: {
                                    id: id
                                },
                                success: function (result) {
                                    datatable.ajax.reload();
                                    swal({
                                        type: 'success',
                                        title: 'Completado',
                                        text: 'El docente ha sido eliminado con éxito',
                                        confirmButtonText: 'Excelente'
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: 'error',
                                        title: 'Error',
                                        confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                                        confirmButtonText: 'Entendido',
                                        text: 'Al parecer el docente tiene información relacionada'
                                    });
                                }
                            });
                        });
                    }
                });
            });
        }
    };

    var select = {
        academicDepartment: {
            load: function () {
                $.ajax({
                    url: "/get-departamentos-academicos/v2".proto().parseURL()
                }).done(function (result) {
                    result.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                    $("#academic_department_filter").select2({
                        data: result,
                        //minimumResultsForSearch: -1
                    }).on("change",
                        function () {
                            events.reloadTable();
                        });
                });
            },
            init: function () {
                this.load();
            }
        },
        regime: {
            load: function () {
                $.ajax({
                    url: "/get-regimenes"
                })
                    .done(function (e) {
                        e.unshift({ id: _app.constants.guid.empty, text: "Todos" });

                        $("#regime_filter").select2({
                            data: e
                        });
                    });
            },
            events: {
                onChange: function () {
                    $("#regime_filter").on("change", function () {
                        var id = $(this).val();
                        select.category.load(id);
                        select.condition.load(id);
                        select.dedication.load(id);

                        events.reloadTable();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        category: {
            load: function (id) {
                $("#category_filter").empty();
                if (id == _app.constants.guid.empty) {
                    $("#category_filter").select2({
                        disabled: true
                    });
                } else {
                    $.ajax({
                        url: `/categorias-laborales/get?laborRegimenId=${id}`
                    })
                        .done(function (e) {
                            e.unshift({ id: _app.constants.guid.empty, text: "Todos" });
                            $("#category_filter").select2({
                                data: e,
                                disabled: false
                            });
                        });
                }
            },
            events: {
                onChange: function () {
                    $("#category_filter").on("change", function () {
                        events.reloadTable();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        condition: {
            load: function (id) {
                $("#conditions_filter").empty();
                if (id == _app.constants.guid.empty) {
                    $("#conditions_filter").select2({
                        disabled: true
                    });
                } else {
                    $.ajax({
                        url: `/condiciones-laborales/get?laborRegimenId=${id}`
                    })
                        .done(function (e) {
                            e.unshift({ id: _app.constants.guid.empty, text: "Todos" });
                            $("#conditions_filter").select2({
                                data: e,
                                disabled: false
                            });
                        });
                }
            },
            events: {
                onChange: function () {
                    $("#conditions_filter").on("change", function () {
                        events.reloadTable();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        dedication: {
            load: function (id) {
                $("#dedications_filter").empty();
                if (id == _app.constants.guid.empty) {
                    $("#dedications_filter").select2({
                        disabled: true
                    });
                } else {
                    $.ajax({
                        url: `/dedicacion/get?laborRegimenId=${id}`
                    })
                        .done(function (e) {
                            e.unshift({ id: _app.constants.guid.empty, text: "Todos" });
                            $("#dedications_filter").select2({
                                data: e,
                                disabled: false
                            });
                        });
                }
            },
            events: {
                onChange: function () {
                    $("#dedications_filter").on("change", function () {
                        events.reloadTable();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
            }
        },
        studyLevel: {
            load: function () {
                $("#max_study_level_select").select2();

                $("#max_study_level_select").on("change", function () {
                    events.reloadTable();
                })
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select.academicDepartment.init();
            select.regime.init();
            select.condition.init();
            select.dedication.init();
            select.category.init();
            select.studyLevel.init();
        }

    };

    return {
        init: function () {
            datatable = $("#tbl-data").DataTable(options);
            events.init();
            $("#exportAsPdf").on("click", function () {
                window.open(buildPdfUrl(), "_blank");
            });
            $("#exportAsExcel").on("click", function () {
                window.open(buildExcelUrl(), "_blank");
            });
            $("#search").doneTyping(function () {
                events.reloadTable();
            });

            select.init();
        }
    };

}();

$(function () {
    TeacherTable.init();
});