var InitApp = function () {
    var datatable = {
        teachers: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/plana-docente/docente/lista`.proto().parseURL(),
                data: function(data){
                    data.search = $("#search").val();
                    data.termId = $("#term-select").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Docente",
                        data: "name",
                        orderable: false
                    },
                    {
                        title: "Doc. Identidad",
                        data: "dni",
                        orderable: false
                    },
                    {
                        title: "Clase",
                        data: "condition",
                        orderable: false
                    },
                    {
                        title: "Dedicación",
                        data: "dedication",
                        orderable: false
                    },
                    {
                        title: "Información Laboral",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Edit
                            template += "<button ";
                            template += "class='btn btn-info ";
                            template += "m-btn btn-sm m-btn--icon btn-informacion' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<span><i class='la la-edit'></i><span>Info</span></span></button> ";
                            return template;
                        }
                    }
                ]
            }),
            init: function () {
                datatable.teachers.object = $("#data-table").DataTable(datatable.teachers.options);
                this.events();
            },
            reload: function () {
                datatable.teachers.object.ajax.reload();
            },
            events: function () {
                $("#data-table").on('click', '.btn-informacion', function () {
                    var id = $(this).data("id");
                    modal.info.show(id);
                });
            }

        },
        init: function () {
            datatable.teachers.init();
        }
    };

    var select2 = {
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get?yearDifference=2",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#term-select").select2({
                            data: e,
                            placeholder: "Seleccionar periodo"
                        });

                        datatable.init();
                    })
            },
            events: {
                onChange: function () {
                    $("#term-select").on("change", function () {
                        datatable.teachers.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
            }
        },
        init: function () {
            select2.term.init();
        }
    };

    var modal = {
        infoTable: {
            object: $("#user_records"),
            datatable: {
                object: null,
                options: {
                    ajax: {
                        url: "/plana-docente/docente/cargar/informacion-laboral/datatable".proto().parseURL(),
                        type: "GET",
                        dataType: "JSON",
                        data: function (data) {
                            delete data.columns;
                            data.userId = $("#current_userId_selected").val();
                        }
                    },
                    columns: [
                        {
                            title: "Número de Resolución",
                            data: "resolutionNumber"
                        },
                        {
                            title: "Tipo de Resolución",
                            data: "scaleResolutionType"
                        },
                        {
                            title: "Desde",
                            data: "beginDate"
                        },
                        {
                            title: "Hasta",
                            data: "endDate"
                        },
                        {
                            title: "Tipo de Documento",
                            data: "documentType"
                        },
                        {
                            title: "Cargo",
                            data: "laborPosition"
                        },
                        {
                            title: "Categoria",
                            data: "category"
                        },
                        {
                            title: "Observaciones",
                            data: "observations"
                        }  
                    ]
                },
                reload: function () {
                    if (this.object == null) {
                        this.object = $("#report_records_datatble").DataTable(this.options);
                    } else {
                        this.object.ajax.reload();
                    }
                }
            }
        },
        info: {
            load: function (id) {
                $.ajax({
                    url: `/plana-docente/docente/cargar/informacion-laboral/${id}`.proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    console.log(result);
                    $("#TeacherName").text(`Nombre Completo: ${result.fullName}`);
                    $("#StudySpecialty").text(`Especialidad: ${result.specialty}`);
                    $("#StudyInstitution").text(`Institución: ${result.institution}`);
                    $("#StudyInstitutionType").text(`Tipo de Institución: ${result.institutionType}`);
                    $("#StudyExpeditionDate").text(`Fecha de Expedición: ${result.expeditionDate}`);
                    $("#StudyCountry").text(`Pais: ${result.country}`);
                    $("#StudyDepartment").text(`Departamento: ${result.department}`);
                    $("#StudyProvince").text(`Provincia: ${result.province}`);
                    $("#StudyDistrict").text(`Distrito: ${result.district}`);

                    var joinedBeforeLaw30220 = "-";

                    if (result.joinedBeforeLaw30220 != null) {
                        joinedBeforeLaw30220 = result.joinedBeforeLaw30220 ? "Sí" : "No"; 
                    }
                    $("#law30220").text(`¿ERA DOCENTE UNIVERSITARIO A LA ENTRADA EN VIGENCIA DE LA LEY #30220?: ${joinedBeforeLaw30220}`);

                }).fail(function (error) {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                    if (error.responseText !== null && error.responseText !== "") $("#add_form_msg_txt").html(error.responseText);
                    else $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                    $("#add_form_msg").removeClass("m--hide").show();
                }).always(function () {

                });
            },
            show: function (id) {
                $("#infoModal").modal("toggle");
                $("#current_userId_selected").val(id);
                this.load(id);
                modal.infoTable.datatable.reload();
            },
            clear: function () {
                
            },
            events: function () {
                $("#infoModal").on("hidden.bs.modal", function () {
                    modal.info.clear();
                });
            }
        },  
        init: function () {
            this.info.events();
        }

    };

    var search = {
        init: function () {
            $("#search").donetyping(function () {
                datatable.teachers.object.ajax.reload();
            });
        }
    };
    return {
        init: function () {
            search.init();
            select2.init();
            modal.init();
        }
    }
}();

$(function () {
    InitApp.init();
});

