$(document).ready(function () {
    $('#Poster').on('change', function () {
        // السطر دة ع لو عملت سيف وعندي ليبول مملتهوش ياليبانات يجبلي تحت الليبول رساله ان اليوبول دة مطلوب لازم يتملي بالبيانات  
        // الجزء الي هيحط اسم الصورة لما اختارها في ال(ليبول) بدل كلمه سليكت بوستر فديو رقم 8
        var selectedFile = $(this).val().split('\\').pop();
        $(this).siblings('label').text(selectedFile);

        // الجزء الي هيخلي الصورة واضحة فديو رقم 8

        var posterContainer = $('#poster-container');
        var image = window.URL.createObjectURL(this.files[0]);

        posterContainer.removeClass('d-none');  
        posterContainer.find('img').attr('src', image);
    });
    // هنا علشان لما يجبلي الكلاندر يبقا فيها السنين وميجبش الشهر واليوم وبحدد من سنه كام لكام بس الي تظهر في الكلاندر
    $('#Year').datepicker({
        format: 'yyyy',
        viewMode: 'years',
        minViewMode: 'years',
        autoclose: true,
        startDate: new Date('1950-01-01'),
        endDate: new Date()
    });
});