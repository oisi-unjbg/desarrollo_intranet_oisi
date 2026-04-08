var recordGeneration = function () {

    var private = {
        objects: {}
    };

    var options = {
        columnDefs: [
            { "orderable": false, "targets": [4] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: ("/admin/generacion-constancias/listar").proto().parseURL(),
            data: function (values) {
                values.searchValue = $("#search").val();
                values.careerId = $("#select2-career").val();
                values.facultyId = $("#select2-faculty").val();
            }
        },
        columns: [

            { data: "userName" },
            { data: "fullName" },
            { data: "careerName" },
            { data: "facultyName" },            
            {
                data: null,
                render: function (data, type, row, meta) {                    
                    return `<button type="button" data-id="${data.id}" data-merit="${data.currentMeritOrder}" data-graduated="${data.isGraduated}" class="btn btn-info details"> Ver Constancias </button>`;
                  
                }                                
            }
        ]
    };

    var optionsRecords = {
        columnDefs: [
            { "orderable": false, "targets": [1] }
        ],
        ajax: {
            type: "GET",
            dataType: "JSON",
            url: "",
            data: function (values) {
                values.searchValue = $("#search-records").val();
            }
        },
        currentMerit: 1,
        columns: [

            { data: "description" },                        
            {
                data: null,
                render: function (data, type, row, meta) {
                    var url = (data.url).proto().parseURL();            
                  
                    return `<a href="${url}" target="_blank" class="btn btn-info btn-sm m-btn m-btn--icon btn-generate"  title="Generar"><i class="la la-download"></i></a>`;                                       

                }
            }
        ]
    };

    var select2 = {
        init: function () {
            this.career.init();
            this.faculty.init();
        },
        career: {
            init: function () {
                this.ajax();
                this.onChange();
            },
            ajax: function () {
              
                $("#select2-career").select2({
                    placeholder: "Seleccione una carrera"
                });

                $.ajax({
                    type: "GET",
                    url: ("/admin/generacion-constancias/listar-carreras").proto().parseURL()
                })
                .done(function (result) {
                    var data = $.map(result, function (item) {
                        return { id: item.id, text: item.name };
                    });                    

                    $("#select2-career").select2({
                        placeholder: "Seleccione una carrera",
                        data: data,
                        allowClear: true
                    });                  
                });
            },
            onChange: function () {
                $("#select2-career").on("change", function (e) {
                    private.objects["tbl-data"].draw();
                });
            }
        },
        faculty: {
            init: function () {
                this.ajax();
                this.onChange();
            },
            ajax: function () {
                $("#select2-faculty").select2({
                    placeholder: "Seleccione una facultad"
                });

                $.ajax({
                    type: "GET",
                    url: ("/admin/generacion-constancias/listar-facultades").proto().parseURL()
                })
                    .done(function (result) {
                        var data = $.map(result, function (item) {
                            return { id: item.id, text: item.name };
                        });                       

                        $("#select2-faculty").select2({
                            placeholder: "Seleccione una facultad",
                            data: data,
                            allowClear: true
                        });
                    });
            },
            onChange: function () {
                $("#select2-faculty").on("change", function (e) {
                    private.objects["tbl-data"].draw();
                });
            }
        }
    };

    var inputs = {
        init: function () {
            $("#search").doneTyping(function () {
                private.objects["tbl-data"].draw();
            });
            $("#search-records").doneTyping(function () {
                private.objects["tbl-data-records"].draw();
            });
        }
    };

    var form = {    
        load: {   
            download: function (url, button) {                
                $.fileDownload(url, {
                    httpMethod: 'GET', successCallback: function (url) {
                        //button.removeLoader();
                        toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                    }
                });
        w
            }
        }
    };

    //var modal = {
    //    init: function () {
    //        private.objects["record_modal"] = $("#record_modal");                        
    //    }
    //};   

    var events = {   
        datatable_init: function () {
            private.objects["tbl-data"].on("click", ".details",
                function () {                    
                    var uid = $(this).data("id");
                    var currentMerit = $(this).data("merit");
                    var isGraduated = $(this).data("graduated");
                    $("#record_modal").modal('show');
                    optionsRecords.ajax.url = `/admin/generacion-constancias/listar-constancias/${uid}/${currentMerit}/${isGraduated}`.proto().parseURL();                     
                    if (private.objects["tbl-data-records"] != null) {
                        private.objects["tbl-data-records"].destroy();
                    }
                    dataTableRecords.init();
                });
        }

    };

    var dataTable = {
        init: function () {
            private.objects["tbl-data"] = $("#tbl-data").DataTable(options);
            events.datatable_init();
        }
    };

    var dataTableRecords = {
        init: function () {
            private.objects["tbl-data-records"] = $("#tbl-data-records").DataTable(optionsRecords);
        }
    };
    
    return {
        init: function () {
            dataTable.init();            
            inputs.init();
            select2.init();
        }
    };

}();

$(function () {
    recordGeneration.init();
});
