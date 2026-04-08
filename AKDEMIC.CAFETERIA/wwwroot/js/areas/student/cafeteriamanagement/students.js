var InitApp = function () {
    var lstAddes = [];
    var lstDeleteds = [];
    var lstAddCheckeds = [];


    var action = function () {
        $("#btn_change").on('click', function () {
            $(this).addLoader();
            var stateClearBtn = $("#checkall").is(":checked");
            var careerId = $("#career_select").val();
            var formData = new FormData();
            formData.append("IsCheckAll", stateClearBtn);
            formData.append("CareerId", careerId);
            for (var z = 0; z < lstAddes.length; z++) {
                formData.append(`LstToAdd[${z}]`, lstAddes[z]["studentId"]);
            }
            for (var x = 0; x < lstDeleteds.length; x++) {
                formData.append(`LstToAvoid[${x}]`, lstDeleteds[x]["studentId"]);
            }            
            
            $.ajax({
                type: 'POST',
                url: `/estudiante/gestion-cafeteria/guardar-estudiantes`.proto().parseURL(),
                processData: false,
                contentType: false,
                data: formData,
                success: function () {
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);                  
                },
                error: function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);                    
                },
                complete: function () {
                    $("#btn_change").removeLoader();
                }
            });
            

        });
    };


    
    var select = function () {
        $('#career_select').select2({
            allowClear: true,
            placeholder: "Buscar..",
            ajax: {
                type: 'GET',
                url: ("/estudiante/gestion-cafeteria/obtener-carreras").proto().parseURL(),
                delay: 1000,
                data: function (params) {
                    return {
                        searchValue: params.term
                    };
                },
                processResults: function (data) {
                    return {
                        results: data.results
                    };
                    //return {
                    //    results: $.map(result, function (item) {
                    //        return {
                    //            text: item.text,
                    //            id: item.id
                    //        }
                    //    })
                    //};
                },
                escapeMarkup: function (markup) {
                    return markup;
                },
                minimumInputLength: 1
            }
        });   
        $("#career_select").on('change', function () {
            lstDeleteds = [];
            lstAddes = [];
            $("#checkall").prop('checked', false);
            datatable.students.reload();
        });
    };
    var datatable = {
        students: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: `/estudiante/gestion-cafeteria/estudiantes/listar`.proto().parseURL(),
                data: function (data) {
                    data.searchValue = $("#search").val();
                    data.isAllChecked = $("#checkall").is(":checked") ? true : false;
                    data.careerId = $("#career_select").val();
                    
                },
                pageLength: 25,
                orderable: [],
                columns: [                    
                    {
                        title: "Nombre Completo",
                        data: "fullName"
                    },
                    {
                        title: "Carrera",
                        data: "career"
                    },
                    {                        
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            if (data.hasService) {                                
                                template += `<input data-id='${data.id}' class="cuack" type="checkbox" checked>`;
                            } else {
                                if (lstAddCheckeds.length > 0) {
                                    if (lstAddCheckeds.findIndex(x=>x.studentId === data.id) === -1) {
                                        template += `<input data-id='${data.id}' class="cuack" type="checkbox">`;    
                                    } else {
                                        template += `<input data-id='${data.id}' class="cuack" type="checkbox" checked>`;    
                                    }
                                } else {
                                    template += `<input data-id='${data.id}' class="cuack" type="checkbox">`;
                                }
                                
                            }
                            return template;
                        }
                    }
                ]
            }),
            events: function () {

            },
            init: function () {
                datatable.students.object = $("#data-table").DataTable(datatable.students.options);
            },
            reload: function () {
                datatable.students.object.ajax.reload();
            }
        },
        init: function () {
            datatable.students.init();
            $("#checkall").on('click', function () {
                datatable.students.object
                    .column(2)
                    .nodes()
                    .to$()
                    .find("input[class='cuack']")
                    .prop('checked', this.checked);
                lstDeleteds = [];
                lstAddes = [];
            });
            datatable.students.object.on('change', '.cuack', function () {
                var addIndex = 0;
                var avoidIndex = 0;
                var checkedIndex = 0;
                if ($(this).is(":checked")) {
                    var objectToAddWithCheck = { "studentId": $(this).data('id') };
                    lstAddCheckeds.push(objectToAddWithCheck);
                } else {
                    for (var c = 0; c < lstAddCheckeds.length; c += 1) {
                        if (lstAddCheckeds[c]["studentId"] === $(this).data('id')) {
                            checkedIndex = c;
                            break;
                        }
                    }
                    lstAddCheckeds.splice(checkedIndex, 1);        
                }

                if ($("#checkall").is(":checked")) {
                    if ($(this).is(":checked") === false) {
                        var objectToAdd = { "studentId": $(this).data('id') };
                        lstDeleteds.push(objectToAdd);
                        //console.log("Evitar: " + lstDeleteds.length);
                    } else {
                        var count = 0;
                        for (var i = 0; i < lstDeleteds.length; i += 1) {
                            if (lstDeleteds[i]["studentId"] === $(this).data('id')) {
                                count = i;
                                break;
                            }
                        }
                        lstDeleteds.splice(count, 1);
                        //console.log("Evitar: " + lstDeleteds.length);     
                    }
                } else {
                    if ($(this).is(":checked")) {
                        var objectToAdd2 = { "studentId": $(this).data('id') };
                        for (var p = 0; p < lstDeleteds.length; p += 1) {
                            if (lstDeleteds[p]["studentId"] === $(this).data('id')) {
                                avoidIndex = p;
                                break;
                            }
                        }
                        lstDeleteds.splice(avoidIndex, 1);                        
                        lstAddes.push(objectToAdd2);
                        //console.log("A agregar: " + lstAddes.length + "....... A eliminar " + lstDeleteds.length);    
                    
                    } else {
                        if (lstAddes.length > 0) {
                            for (var j = 0; i < lstAddes.length; j += 1) {
                                if (lstAddes[j]["studentId"] === $(this).data('id')) {
                                    avoidIndex = j;
                                    break;
                                }
                            }
                            lstAddes.splice(avoidIndex, 1);
                            //console.log("Eliminado: " + lstAddes);
                        } else {
                            var objectToAdd3 = { "studentId": $(this).data('id') };
                            lstDeleteds.push(objectToAdd3);
                        }
                        //console.log("A agregar: " + lstAddes.length + "....... A eliminar " + lstDeleteds.length );           
                    }

                }


                
            });
        }
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        }
    };
    return {
        init: function () {
            search.init();
            select();
            datatable.init();
            action();

        }
    };
}();

$(function () {
    InitApp.init();
})