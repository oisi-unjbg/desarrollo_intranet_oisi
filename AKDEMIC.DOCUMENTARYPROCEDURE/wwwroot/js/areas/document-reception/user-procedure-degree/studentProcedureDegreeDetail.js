var studentProcedureDegree = function () {

    var select2 = function () {

        var studentId = $("#StudentId").val();
        $.ajax({
            type: "GET",
            url: `/mesa-partes/grados-titulos/getprocedures/${studentId}`.proto().parseURL()
        }).done(function (data) {
            $(".select-procedure").select2({
                data: data
            }).trigger('change');

        });
    };

    var loadSelect = function () {
        var elements = document.getElementById("form-save").elements;
        var studentId = $("#StudentId").val();
        for (var i = 0; i < elements.length; i++)
        { 
            if (elements[i].type === "select-one")
            {
                var id = $(elements[i]).data('id');
                var inputVal = $("#" + id).val(); 

                console.log(inputVal);
                if (inputVal !== "00000000-0000-0000-0000-000000000000")
                {                    
                    console.log("InputVal" + inputVal);
                    
                    var valTemp = $(elements[i]).val();
                    console.log("SElect" +valTemp);
                }
            }
        }
    }


    var events= {
        init: function () {
            $(".btn-submit").on('click', function () {
          
                var elements = document.getElementById("form-save").elements;
                var array = new Array();
                for (var i = 0; i < elements.length; i++) { 
                 
                    if (elements[i].type === "file") {  
                        var data = new FormData();   
                        data.append("Id", $(elements[i]).data('id'));
                        data.append("File", $(elements[i]).prop('files')[0]);
                        data.append("UserProcedureDegreeId", $("#UserProcedureDegreeId").val());  

                         $.ajax({ 
                            contentType: false,
                            data: data,
                            processData: false,
                            type: 'POST',
                            url: "/mesa-partes/grados-titulos/guardar",
                            xhr: function () {
                                var xhr = new window.XMLHttpRequest();
                                return xhr;
                        }
                        }).always(function (data, textStatus, jqXHR) {
                            
                        }).done(function (data, textStatus, jqXHR) {
                          console.log(data);
                          if (data !== "") {
                            toastr.success(data, _app.constants.toastr.title.success);
                           }
                        }); 
                    }
                    
                    if (elements[i].type === "select-one") {
                        var option = {
                            UserDegreeRequirementId: $(elements[i]).data('id'),
                            UserProcedureId: $(elements[i]).val()
                        };
                        array.push(option);
                    }
                } 
                $.ajax({
                    url: "/mesa-partes/grados-titulos/guardar-tramite",
                    type: 'POST',
                    data: {
                       model: array
                    },
                    success: function () {
                    },
                    error: function () {

                    }
                }); 
                 
            });
        }
    }

    return {
        init: function () {
            select2();
            events.init();
            loadSelect();
        }
    }
}();

$(function () {
    studentProcedureDegree.init();
});
