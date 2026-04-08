

//var loadSteps = function () {
//    var form = $("#example-form");
//    form.validate({
//        errorPlacement: function errorPlacement(error, element) { element.before(error); },
//        submit: {
//            settings: {
//                inputContainer: '.form-group',
//                errorListClass: 'form-control-error',
//                errorClass: 'has-danger'
//            }
//        },
//        rules: {
//            confirm: {
//                equalTo: "#password"
//            }
//        }
//    });
//    var foo = [];
//    form.children("#example-numbers").steps({
//        headerTag: "h3",
//        bodyTag: "section",
//        transitionEffect: "slideLeft",
//        onStepChanging: function (event, currentIndex, newIndex) {
//            return angular.element(document.getElementById('MailView')).scope().isValid();
//        },
//        onFinishing: function (event, currentIndex) {
//            return angular.element(document.getElementById('MailView')).scope().isValid();
//        },
//        onFinished: function (event, currentIndex) {
//            foo = [];
//            $('#select-student :selected').each(function (i, selected) {
//                foo[i] = $(selected).val();
//            });
//            swal({
//                title: $("#title").val(),
//                text: $("#subtitle").val(),
//                type: 'info',
//                showCancelButton: true,
//                confirmButtonColor: '#3085d6',
//                cancelButtonColor: '#d33',
//                confirmButtonText: $("#answer").val(),
//                cancelButtonText: $("#CancelText").val(),
//                showLoaderOnConfirm: true
//            },
//                function (isConfirm) {
//                    if (isConfirm) {
//                        if (foo.length < 1) {
//                            swal(
//                                $("#titleuser").val(),
//                                $("#subtitleuser").val(),
//                                'warning'
//                            );
//                        }
//                        else {
//                            document.getElementById("example-form").submit();
//                        }
//                    } else {
//                        swal($("#titlecancel").val(), $("#subtitlecancel").val(), "error");
//                    }
//                }
//            );
//        }
//    });
//    $('.select2').select2();
//    $(function () {
//        $('.summernote').summernote({
//            height: 200,
//            focus: true
//        });

//        //document.getElementById("#previous").innerHTML = $("#PreviousText").val();
//        //document.getElementById("#next").innerHTML = $("#NextText").val();
//        //document.getElementById("#finish").innerHTML = $("#FinishText").val();
//    });
//};

//setTimeout(loadSteps(), 1000000)

//$(document).ready(function () {
    
//});