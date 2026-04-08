var RequirementDetail = function () {
    var Id = $("#Id").val();
    var private = {
        objects: {}
    };


    var optionsExecution = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            url: `/listado-de-requerimientos-de-usuario/listar-archivos-observation/${Id}`.proto().parseURL()
        },
        columns: [

            { data: "urlFile" },

            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button type="button" class="btn btn-secondary btn-sm download" data-id="${data.id}" > <i class="flaticon-download"></i> </button>`;
                }
            }
        ]
    };


    var dataTableExecution = {
        init: function () {
            private.objects["tbl-files-execute"] = $("#tbl-files-execute").DataTable(optionsExecution);
            eventsExecute();
        }
    };

    var eventsExecute = function () {
        private.objects["tbl-files-execute"].on("click", ".download", function () {
            var aid = $(this).data("id");
            $.fileDownload(`/listado-de-requerimientos-de-usuario/descargar-archivo-ejecucion/${Id}`.proto().parseURL(), {
                httpMethod: 'GET', successCallback: function (url) {

                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                }
            });


        });
    }

    var selectTypeExecute = function () {
        var data = [
                {
                    id: 1,
                    text: "Ninguno"
                },
                {
                    id: 2,
                    text: "Ampliación"
                },
                {
                    id: 3,
                    text: "Redución"
                }
        ];

        $(".select2-type").select2({
            data: data
        });
        $(".select2-type").val($("#executeType").val()).trigger("change");

    }

    var selectDependencies = function () {
        $.ajax({
            type: 'GET',
            url: `/listado-de-requerimientos-de-usuario/obtener-dependencias`.proto().parseURL()
        }).done(function (data) {
            $(".select2-dependency").select2({
                data: data
            });
            $(".select2-dependency").val($("#dependecyIdHidde").val()).trigger("change");
        });

    }

    var selectSuppliers = function () {
        $.ajax({
            type: 'GET',
            url: `/listado-de-requerimientos-de-usuario/obtener-proveedores`.proto().parseURL()
        }).done(function (data) {
            $("#cSupplierId").select2({
                data: data
            });
            $(".select2-supplier").val($("#supplierIdHidde").val()).trigger("change");
        });

    }

    var events = function () {
        private.objects["tbl-files"].on("click", ".download", function () {
            var aid = $(this).data("id");
            $.fileDownload(`/listado-de-requerimientos-de-usuario/descargar-archivo/${aid}`.proto().parseURL(), {
                httpMethod: 'GET', successCallback: function (url) {

                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                }
            });


        });
    };
    var options = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/listado-de-requerimientos-de-usuario/listar-archivos/${Id}`.proto().parseURL()
        },
        columns: [

            { data: "fileName" },

            {
                data: null,
                render: function (data, type, row, meta) {
                    return `<button type="button" class="btn btn-secondary btn-sm download" data-id="${data.id}" > <i class="flaticon-download"></i> </button>`;
                }
            }
        ]
    };

    var options2 = {
        serverSide: true,
        processing: false,
        lengthChange: false,
        lengthMenu: [5],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: `/listado-de-requerimientos-de-usuario/listar-items/${Id}`.proto().parseURL()
        },
        columnDefs: [
            { "orderable": false, "targets": [2] }
        ],
        data: private.objects["lst-items"],
        columns: [
            {
                data: "code"
            },
             {
                 data: "description"
             },
             {
                 data: "codeUnitMeasurement"
             },
             {
                 data: "unitMeasurement"
             },
             {
                 data: null,
                 render: function (data, type, row) {
                     var tmp = "";
                     if (row.type == 1)
                         tmp += "BIENES";
                     if (row.type == 2)
                         tmp += "SERVICIOS";

                     return tmp;
                 }
             },
           {
               data: null,
               render: function (data) {
                   return data.value.toFixed(2);
               }
           },
            {
                data: "quantity"
            },
            {
                data: null,
                render: function (data) {
                    return data.total.toFixed(2);
                }

            },
            {
                data: null,
                render: function (result, type, full, meta) {
                    return `<div class="table-options-section">
								<button data-id="${result.id}" data-classifier="${result.classifier}" data-activity="${result.activity}" data-row="${meta.row}" type="button" class ="btn btn-info btn-sm m-btn m-btn--icon btn-compress" title="Compress"><i class ="la la-compress"></i></button>
                                <button data-id="${result.id}"  data-comment="${result.comment}"  type="button" class ="btn btn-info btn-sm m-btn m-btn--icon btn-comment" title="Comment"><i class ="la la-comment"></i></button>
                                <button data-id="${result.id}" type="button" data-idGoal="${result.idGoal}" data-isdatabase="${result.isdatabase}" data-name="${result.name}" class ="btn btn-info btn-sm m-btn m-btn--icon btn-detail" title="Detalle"><i class ="la la-eye"></i></button>
                        </div>`;
                }
            }
        ]
    };
    var select = {
        programDetail: {
            init: function (value) {
                $.ajax({
                    url: `/listado-de-requerimientos-de-usuario/meta/${value}/get`.proto().parseURL()
                }).done(function (result) {
                    $("#secFunction").val(result.secFunc);
                    $("#program").val(result.program);
                    $("#prodPry").val(result.prodPry);
                    $("#actWork").val(result.actWork);
                    $("#function").val(result.function);
                    $("#divisionFunc").val(result.divisionFunc);
                    $("#description").val(result.description);
                });
            }
        },
        classifier: {
            init: function () {
                $.ajax({
                    type: 'GET',
                    url: "/listado-de-requerimientos-de-usuario/clasificador/get".proto().parseURL()
                }).done(function (result) {
                    $("#classifierSelect").select2({
                        data: result.items,
                        dropdownParent: $(".select2-classifier").closest(".modal-body")
                    });
                    $("#classifierSelect").on("change", function () {
                    }).trigger("change");
                });
            }
        },
        activity: {
            init: function () {
                $.ajax({
                    type: 'GET',
                    url: "/listado-de-requerimientos-de-usuario/actividades/get".proto().parseURL()
                }).done(function (result) {
                    $("#activitySelect").select2({
                        data: result.items,
                        dropdownParent: $(".select2-activity").closest(".modal-body")
                    });
                    $("#activitySelect").on("change", function () {
                    }).trigger("change");
                });
            }
        }

    }
    var datatableitem = {
        itemsRequirement: {
            init: function () {
                private.objects["lst-items"] = [];

                private.objects["tbl-items-requeriment"] = $("#tbl-items-requeriment").DataTable(options2);
                this.events();
            },
            clear: function () {
                filesAdded = private.objects["lst-items"];
                private.objects["tbl-items-requeriment"].clear();
                private.objects["tbl-items-requeriment"].rows.add(private.objects["lst-items"]);
                private.objects["tbl-items-requeriment"].draw();
            },
            events: function () {
                private.objects["tbl-items-requeriment"].on("click", ".btn-detail", function () {
                    var id = $(this).data("id");
                    let idGoal = $(this).data("idgoal");
                    select.programDetail.init(idGoal);
                    $("#upload_modal_goals_to_item").modal("show");
                    $("#upload_modal_goals_to_item").one("hidden.bs.modal",
                    function () {
                    });
                })

                private.objects["tbl-items-requeriment"].on("click", ".btn-comment", function () {
                    var comment = $(this).data("comment");
                    form.comment.show(comment);
                })

                private.objects["tbl-items-requeriment"].on("click", ".btn-compress", function () {
                    var classifier = $(this).data("classifier");
                    var activity = $(this).data("activity");
                    form.compress.show(classifier, activity);
                })
            }
        }
    };

    var form = {

        comment: {
            show: function (comment) {
                $("#comment_item_modal").modal("show");
                form.comment.load(comment);
                $("#comment_item_modal").one("hidden.bs.modal",
                    function () {

                    });
            },
            load: function (comment) {
                var formElements = $("#comment_form").get(0).elements;
                formElements["comment_item"].value = comment;
            }
        },
        compress: {
            show: function (classifier, activity) {
                $("#compress_item_modal").modal("show");
                form.compress.load(classifier, activity);
                $("#compress_item_modal").one("hidden.bs.modal",
                    function () {
                    });
            },
            load: function (classifier, activity) {
                var formElements = $("#compress_form").get(0).elements;
                $("#classifierSelect").val(classifier).trigger("change");
                $("#activitySelect").val(activity).trigger("change");

            }
        }
    };

    var dataTable = {
        init: function () {
            private.objects["tbl-files"] = $("#tbl-files").DataTable(options);
            events();
        }
    };
    return {
        init: function () {
            selectTypeExecute();
            selectDependencies();
            selectSuppliers();
            datatableitem.itemsRequirement.init();
            dataTable.init();
            dataTableExecution.init();
            select.activity.init();
            select.classifier.init();
        }
    };
}();
$(function () {
    RequirementDetail.init();
});