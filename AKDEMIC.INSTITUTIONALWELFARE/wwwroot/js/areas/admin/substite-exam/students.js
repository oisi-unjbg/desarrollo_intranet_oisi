var CourseTable = function () {
    var courseDatatable = null;
    var courseTermId = $("#Id").val();
    var selectedStudents = [];
    //
    var lstAddes = [];
    var lstDeleteds = [];
    var lstAddCheckeds = [];

    var options = getSimpleDataTableConfiguration({
        url: `/admin/examen-sustitutorio/estudiantes/${courseTermId}/getstudents`.proto().parseURL(),
        data: function (data) {
            delete data.columns;
            data.search = $("#search").val();
        },
        //dom: 'Bfrtip',
        //buttons: [
        //    'copy', 'csv', 'excel', 'pdf', 'print'
        //],
        pageLength: 20,
        orderable: [],
        columns: [
            {
                //title: "Usuario",
                data: "code",
                orderable: false
            },
            {
                //title: "Nombre Completo",
                data: "name",
                orderable: false
            },
            {
                data: null,
                orderable: false,
                //title: "Opciones",
                render: function (row) {
                    var tmp = "";
                    var checked = "";

                    if (row.isCheched) {                                
                        checked = 'checked="checked"';
                    } else {
                        if (lstAddCheckeds.length > 0) {
                            if (lstAddCheckeds.findIndex(x=>x.studentId === row.id) === -1) {
                                 checked = '';  
                            } else {
                                 checked = 'checked="checked"';
                            }
                        } else {
                            checked = '';
                        }      
                    }
                    //if (selectedStudents != null && selectedStudents.length > 0 && $.inArray([row.id, row.score], selectedStudents) != -1) {
                    //    checked = 'checked="checked"';
                    //    selectedStudents.push([row.id, row.score]);
                    //}
                    //if ($('#example-select-all').is(':checked')) {
                    //    checked = 'checked="checked"';
                    //    selectedStudents.push([row.id, row.score]);
                    //}
                    //if (row.isCheched) {
                    //    checked = 'checked="checked"';
                    //    selectedStudents.push([row.id, row.score]);
                    //}

                    tmp += `<span class="m-switch">
                               <label>
                                   <input type="checkbox" ${checked} class="checkbox-status" id="isAccepted-${row.id}" data-score="${row.score}" data-id="${row.id}" name="isAccepted">
                                   <span></span>
                               </label>
                           </span>`;

                    return tmp;
                }
            }
        ]
    });

    var events = {
        init: function () {
            $(".m-portlet__body").on("change", ".checkbox-status", function () {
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

                if ($("#example-select-all").is(":checked")) {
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
                //var studentid = $(this).data("id");
                //var score = $(this).data("score");
                //var chech = $(this).is(':checked');
                //var stateClearBtn = $("#example-select-all").is(":checked");
                //
                //var formData = new FormData();
                //
                //formData.append("IsCheckAll", stateClearBtn);
                //formData.append(`Student.StudentId`, studentid);
                //formData.append(`Student.Score`, score);
                //
                //for (var z = 0; z < lstAddes.length; z++) {
                //    formData.append(`LstToAdd[${z}].StudentId`, lstAddes[z]["studentId"]);
                //}
                //for (var x = 0; x < lstDeleteds.length; x++) {
                //    formData.append(`LstToAvoid[${x}]`, lstDeleteds[x]["studentId"]);
                //}  
                //
                //$.ajax({
                //    type: 'POST',
                //    url: `/admin/examen-sustitutorio/estudiantes/${courseTermId}/guardar/${chech}/v2`.proto().parseURL(),
                //    processData: false,
                //    contentType: false,
                //    data: formData,
                //    success: function () {
                //        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);                  
                //    },
                //    error: function (error) {
                //        toastr.error(error.responseText, _app.constants.toastr.title.error);                    
                //    },
                //    complete: function () {
                //        $("#btn_change").removeLoader();
                //    }
                //});                
            });
            // Handle click on "Select all" control
            $('#example-select-all').on('click', function () {
                // Check/uncheck all checkboxes in the table
                //var rows = courseDatatable.rows({ 'search': 'applied' }).nodes();
                //$('input[type="checkbox"]', rows).prop('checked', this.checked)
                //mApp.block(".m-portlet__body",{ 
                //    message: "Espere por favor..."
                //})
                //var chech = $(this).is(':checked');
                //$.ajax({
                //    type: 'POST',
                //    url: `/admin/examen-sustitutorio/estudiantes/${courseTermId}/guardartodos/${chech}/v2`.proto().parseURL(),
                //    processData: false,
                //    contentType: false,
                //    success: function () {
                //        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);                  
                //    },
                //    error: function (error) {
                //        toastr.error(error.responseText, _app.constants.toastr.title.error);                    
                //    },
                //    complete: function () {
                //        //$("#btn_change").removeLoader();
                //        mApp.unblock(".m-portlet__body");
                //    }
                //});
                courseDatatable
                    .column(2)
                    .nodes()
                    .to$()
                    .find("input[class='checkbox-status']")
                    .prop('checked', this.checked);
                lstDeleteds = [];
                lstAddes = [];
            });

            $(".btn-save-students").on('click', function () {
                $(this).addLoader();
                var stateClearBtn = $("#example-select-all").is(":checked");
                var formData = new FormData();
                formData.append("IsCheckAll", stateClearBtn);
                formData.append("CourseTermId", courseTermId);
                for (var z = 0; z < lstAddes.length; z++) {
                    formData.append(`LstToAdd[${z}]`, lstAddes[z]["studentId"]);
                }
                for (var x = 0; x < lstDeleteds.length; x++) {
                    formData.append(`LstToAvoid[${x}]`, lstDeleteds[x]["studentId"]);
                }            
            
                $.ajax({
                    type: 'POST',
                    url: `/admin/examen-sustitutorio/estudiantes/guardartodos/v3`.proto().parseURL(),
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
                        $(".btn-save-students").removeLoader();
                    }
                });
            });
        },
    };

    var datatable = {
        init: function () {
            //if (courseDatatable !== null && courseDatatable !== undefined) {
            //    courseDatatable.destroy();
            //    courseDatatable = null;
            //}
            courseDatatable = $(".students-datatable").DataTable(options);
        },
        reload:function(){
            courseDatatable.ajax.reload();
        }
    }

    var itext = {
        init: function () {
            datatable.init();

            $("#search").doneTyping(function () {
                if (datatable != null && datatable != undefined)
                    datatable.reload();
            });

            events.init();
        }
    }
    return {
        init: function () {
            itext.init();
        }
    }
}();

$(function () {
    CourseTable.init();
});