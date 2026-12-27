namespace MicroShop;

/// <summary>Planted for TDL-416: one switch with 1,320 case labels inside a loop, like a character table.</summary>
public static class Fold
{
    public static int Run(char[] input, char[] output, int at, int length)
    {
        for (int pos = 0; pos < length; ++pos)
        {
            char c = input[pos];
            if (c < '\u0080')
            {
                output[at++] = c;
                continue;
            }

            switch (c)
            {
                case '\u00C0':
                case '\u00C1':
                case '\u00C2':
                case '\u00C3':
                case '\u00C4':
                case '\u00C5':
                case '\u00C6':
                case '\u00C7':
                case '\u00C8':
                case '\u00C9':
                    output[at++] = 'A';
                    break;
                case '\u00CA':
                case '\u00CB':
                case '\u00CC':
                case '\u00CD':
                case '\u00CE':
                case '\u00CF':
                case '\u00D0':
                case '\u00D1':
                case '\u00D2':
                case '\u00D3':
                    output[at++] = 'B';
                    break;
                case '\u00D4':
                case '\u00D5':
                case '\u00D6':
                case '\u00D7':
                case '\u00D8':
                case '\u00D9':
                case '\u00DA':
                case '\u00DB':
                case '\u00DC':
                case '\u00DD':
                    output[at++] = 'C';
                    break;
                case '\u00DE':
                case '\u00DF':
                case '\u00E0':
                case '\u00E1':
                case '\u00E2':
                case '\u00E3':
                case '\u00E4':
                case '\u00E5':
                case '\u00E6':
                case '\u00E7':
                    output[at++] = 'D';
                    break;
                case '\u00E8':
                case '\u00E9':
                case '\u00EA':
                case '\u00EB':
                case '\u00EC':
                case '\u00ED':
                case '\u00EE':
                case '\u00EF':
                case '\u00F0':
                case '\u00F1':
                    output[at++] = 'E';
                    output[at++] = 'e';
                    break;
                case '\u00F2':
                case '\u00F3':
                case '\u00F4':
                case '\u00F5':
                case '\u00F6':
                case '\u00F7':
                case '\u00F8':
                case '\u00F9':
                case '\u00FA':
                case '\u00FB':
                    output[at++] = 'F';
                    break;
                case '\u00FC':
                case '\u00FD':
                case '\u00FE':
                case '\u00FF':
                case '\u0100':
                case '\u0101':
                case '\u0102':
                case '\u0103':
                case '\u0104':
                case '\u0105':
                    output[at++] = 'G';
                    break;
                case '\u0106':
                case '\u0107':
                case '\u0108':
                case '\u0109':
                case '\u010A':
                case '\u010B':
                case '\u010C':
                case '\u010D':
                case '\u010E':
                case '\u010F':
                    output[at++] = 'H';
                    break;
                case '\u0110':
                case '\u0111':
                case '\u0112':
                case '\u0113':
                case '\u0114':
                case '\u0115':
                case '\u0116':
                case '\u0117':
                case '\u0118':
                case '\u0119':
                    output[at++] = 'I';
                    break;
                case '\u011A':
                case '\u011B':
                case '\u011C':
                case '\u011D':
                case '\u011E':
                case '\u011F':
                case '\u0120':
                case '\u0121':
                case '\u0122':
                case '\u0123':
                    output[at++] = 'J';
                    output[at++] = 'e';
                    break;
                case '\u0124':
                case '\u0125':
                case '\u0126':
                case '\u0127':
                case '\u0128':
                case '\u0129':
                case '\u012A':
                case '\u012B':
                case '\u012C':
                case '\u012D':
                    output[at++] = 'K';
                    break;
                case '\u012E':
                case '\u012F':
                case '\u0130':
                case '\u0131':
                case '\u0132':
                case '\u0133':
                case '\u0134':
                case '\u0135':
                case '\u0136':
                case '\u0137':
                    output[at++] = 'L';
                    break;
                case '\u0138':
                case '\u0139':
                case '\u013A':
                case '\u013B':
                case '\u013C':
                case '\u013D':
                case '\u013E':
                case '\u013F':
                case '\u0140':
                case '\u0141':
                    output[at++] = 'M';
                    break;
                case '\u0142':
                case '\u0143':
                case '\u0144':
                case '\u0145':
                case '\u0146':
                case '\u0147':
                case '\u0148':
                case '\u0149':
                case '\u014A':
                case '\u014B':
                    output[at++] = 'N';
                    break;
                case '\u014C':
                case '\u014D':
                case '\u014E':
                case '\u014F':
                case '\u0150':
                case '\u0151':
                case '\u0152':
                case '\u0153':
                case '\u0154':
                case '\u0155':
                    output[at++] = 'O';
                    output[at++] = 'e';
                    break;
                case '\u0156':
                case '\u0157':
                case '\u0158':
                case '\u0159':
                case '\u015A':
                case '\u015B':
                case '\u015C':
                case '\u015D':
                case '\u015E':
                case '\u015F':
                    output[at++] = 'P';
                    break;
                case '\u0160':
                case '\u0161':
                case '\u0162':
                case '\u0163':
                case '\u0164':
                case '\u0165':
                case '\u0166':
                case '\u0167':
                case '\u0168':
                case '\u0169':
                    output[at++] = 'Q';
                    break;
                case '\u016A':
                case '\u016B':
                case '\u016C':
                case '\u016D':
                case '\u016E':
                case '\u016F':
                case '\u0170':
                case '\u0171':
                case '\u0172':
                case '\u0173':
                    output[at++] = 'R';
                    break;
                case '\u0174':
                case '\u0175':
                case '\u0176':
                case '\u0177':
                case '\u0178':
                case '\u0179':
                case '\u017A':
                case '\u017B':
                case '\u017C':
                case '\u017D':
                    output[at++] = 'S';
                    break;
                case '\u017E':
                case '\u017F':
                case '\u0180':
                case '\u0181':
                case '\u0182':
                case '\u0183':
                case '\u0184':
                case '\u0185':
                case '\u0186':
                case '\u0187':
                    output[at++] = 'T';
                    output[at++] = 'e';
                    break;
                case '\u0188':
                case '\u0189':
                case '\u018A':
                case '\u018B':
                case '\u018C':
                case '\u018D':
                case '\u018E':
                case '\u018F':
                case '\u0190':
                case '\u0191':
                    output[at++] = 'U';
                    break;
                case '\u0192':
                case '\u0193':
                case '\u0194':
                case '\u0195':
                case '\u0196':
                case '\u0197':
                case '\u0198':
                case '\u0199':
                case '\u019A':
                case '\u019B':
                    output[at++] = 'V';
                    break;
                case '\u019C':
                case '\u019D':
                case '\u019E':
                case '\u019F':
                case '\u01A0':
                case '\u01A1':
                case '\u01A2':
                case '\u01A3':
                case '\u01A4':
                case '\u01A5':
                    output[at++] = 'W';
                    break;
                case '\u01A6':
                case '\u01A7':
                case '\u01A8':
                case '\u01A9':
                case '\u01AA':
                case '\u01AB':
                case '\u01AC':
                case '\u01AD':
                case '\u01AE':
                case '\u01AF':
                    output[at++] = 'X';
                    break;
                case '\u01B0':
                case '\u01B1':
                case '\u01B2':
                case '\u01B3':
                case '\u01B4':
                case '\u01B5':
                case '\u01B6':
                case '\u01B7':
                case '\u01B8':
                case '\u01B9':
                    output[at++] = 'Y';
                    output[at++] = 'e';
                    break;
                case '\u01BA':
                case '\u01BB':
                case '\u01BC':
                case '\u01BD':
                case '\u01BE':
                case '\u01BF':
                case '\u01C0':
                case '\u01C1':
                case '\u01C2':
                case '\u01C3':
                    output[at++] = 'Z';
                    break;
                case '\u01C4':
                case '\u01C5':
                case '\u01C6':
                case '\u01C7':
                case '\u01C8':
                case '\u01C9':
                case '\u01CA':
                case '\u01CB':
                case '\u01CC':
                case '\u01CD':
                    output[at++] = 'A';
                    break;
                case '\u01CE':
                case '\u01CF':
                case '\u01D0':
                case '\u01D1':
                case '\u01D2':
                case '\u01D3':
                case '\u01D4':
                case '\u01D5':
                case '\u01D6':
                case '\u01D7':
                    output[at++] = 'B';
                    break;
                case '\u01D8':
                case '\u01D9':
                case '\u01DA':
                case '\u01DB':
                case '\u01DC':
                case '\u01DD':
                case '\u01DE':
                case '\u01DF':
                case '\u01E0':
                case '\u01E1':
                    output[at++] = 'C';
                    break;
                case '\u01E2':
                case '\u01E3':
                case '\u01E4':
                case '\u01E5':
                case '\u01E6':
                case '\u01E7':
                case '\u01E8':
                case '\u01E9':
                case '\u01EA':
                case '\u01EB':
                    output[at++] = 'D';
                    output[at++] = 'e';
                    break;
                case '\u01EC':
                case '\u01ED':
                case '\u01EE':
                case '\u01EF':
                case '\u01F0':
                case '\u01F1':
                case '\u01F2':
                case '\u01F3':
                case '\u01F4':
                case '\u01F5':
                    output[at++] = 'E';
                    break;
                case '\u01F6':
                case '\u01F7':
                case '\u01F8':
                case '\u01F9':
                case '\u01FA':
                case '\u01FB':
                case '\u01FC':
                case '\u01FD':
                case '\u01FE':
                case '\u01FF':
                    output[at++] = 'F';
                    break;
                case '\u0200':
                case '\u0201':
                case '\u0202':
                case '\u0203':
                case '\u0204':
                case '\u0205':
                case '\u0206':
                case '\u0207':
                case '\u0208':
                case '\u0209':
                    output[at++] = 'G';
                    break;
                case '\u020A':
                case '\u020B':
                case '\u020C':
                case '\u020D':
                case '\u020E':
                case '\u020F':
                case '\u0210':
                case '\u0211':
                case '\u0212':
                case '\u0213':
                    output[at++] = 'H';
                    break;
                case '\u0214':
                case '\u0215':
                case '\u0216':
                case '\u0217':
                case '\u0218':
                case '\u0219':
                case '\u021A':
                case '\u021B':
                case '\u021C':
                case '\u021D':
                    output[at++] = 'I';
                    output[at++] = 'e';
                    break;
                case '\u021E':
                case '\u021F':
                case '\u0220':
                case '\u0221':
                case '\u0222':
                case '\u0223':
                case '\u0224':
                case '\u0225':
                case '\u0226':
                case '\u0227':
                    output[at++] = 'J';
                    break;
                case '\u0228':
                case '\u0229':
                case '\u022A':
                case '\u022B':
                case '\u022C':
                case '\u022D':
                case '\u022E':
                case '\u022F':
                case '\u0230':
                case '\u0231':
                    output[at++] = 'K';
                    break;
                case '\u0232':
                case '\u0233':
                case '\u0234':
                case '\u0235':
                case '\u0236':
                case '\u0237':
                case '\u0238':
                case '\u0239':
                case '\u023A':
                case '\u023B':
                    output[at++] = 'L';
                    break;
                case '\u023C':
                case '\u023D':
                case '\u023E':
                case '\u023F':
                case '\u0240':
                case '\u0241':
                case '\u0242':
                case '\u0243':
                case '\u0244':
                case '\u0245':
                    output[at++] = 'M';
                    break;
                case '\u0246':
                case '\u0247':
                case '\u0248':
                case '\u0249':
                case '\u024A':
                case '\u024B':
                case '\u024C':
                case '\u024D':
                case '\u024E':
                case '\u024F':
                    output[at++] = 'N';
                    output[at++] = 'e';
                    break;
                case '\u0250':
                case '\u0251':
                case '\u0252':
                case '\u0253':
                case '\u0254':
                case '\u0255':
                case '\u0256':
                case '\u0257':
                case '\u0258':
                case '\u0259':
                    output[at++] = 'O';
                    break;
                case '\u025A':
                case '\u025B':
                case '\u025C':
                case '\u025D':
                case '\u025E':
                case '\u025F':
                case '\u0260':
                case '\u0261':
                case '\u0262':
                case '\u0263':
                    output[at++] = 'P';
                    break;
                case '\u0264':
                case '\u0265':
                case '\u0266':
                case '\u0267':
                case '\u0268':
                case '\u0269':
                case '\u026A':
                case '\u026B':
                case '\u026C':
                case '\u026D':
                    output[at++] = 'Q';
                    break;
                case '\u026E':
                case '\u026F':
                case '\u0270':
                case '\u0271':
                case '\u0272':
                case '\u0273':
                case '\u0274':
                case '\u0275':
                case '\u0276':
                case '\u0277':
                    output[at++] = 'R';
                    break;
                case '\u0278':
                case '\u0279':
                case '\u027A':
                case '\u027B':
                case '\u027C':
                case '\u027D':
                case '\u027E':
                case '\u027F':
                case '\u0280':
                case '\u0281':
                    output[at++] = 'S';
                    output[at++] = 'e';
                    break;
                case '\u0282':
                case '\u0283':
                case '\u0284':
                case '\u0285':
                case '\u0286':
                case '\u0287':
                case '\u0288':
                case '\u0289':
                case '\u028A':
                case '\u028B':
                    output[at++] = 'T';
                    break;
                case '\u028C':
                case '\u028D':
                case '\u028E':
                case '\u028F':
                case '\u0290':
                case '\u0291':
                case '\u0292':
                case '\u0293':
                case '\u0294':
                case '\u0295':
                    output[at++] = 'U';
                    break;
                case '\u0296':
                case '\u0297':
                case '\u0298':
                case '\u0299':
                case '\u029A':
                case '\u029B':
                case '\u029C':
                case '\u029D':
                case '\u029E':
                case '\u029F':
                    output[at++] = 'V';
                    break;
                case '\u02A0':
                case '\u02A1':
                case '\u02A2':
                case '\u02A3':
                case '\u02A4':
                case '\u02A5':
                case '\u02A6':
                case '\u02A7':
                case '\u02A8':
                case '\u02A9':
                    output[at++] = 'W';
                    break;
                case '\u02AA':
                case '\u02AB':
                case '\u02AC':
                case '\u02AD':
                case '\u02AE':
                case '\u02AF':
                case '\u02B0':
                case '\u02B1':
                case '\u02B2':
                case '\u02B3':
                    output[at++] = 'X';
                    output[at++] = 'e';
                    break;
                case '\u02B4':
                case '\u02B5':
                case '\u02B6':
                case '\u02B7':
                case '\u02B8':
                case '\u02B9':
                case '\u02BA':
                case '\u02BB':
                case '\u02BC':
                case '\u02BD':
                    output[at++] = 'Y';
                    break;
                case '\u02BE':
                case '\u02BF':
                case '\u02C0':
                case '\u02C1':
                case '\u02C2':
                case '\u02C3':
                case '\u02C4':
                case '\u02C5':
                case '\u02C6':
                case '\u02C7':
                    output[at++] = 'Z';
                    break;
                case '\u02C8':
                case '\u02C9':
                case '\u02CA':
                case '\u02CB':
                case '\u02CC':
                case '\u02CD':
                case '\u02CE':
                case '\u02CF':
                case '\u02D0':
                case '\u02D1':
                    output[at++] = 'A';
                    break;
                case '\u02D2':
                case '\u02D3':
                case '\u02D4':
                case '\u02D5':
                case '\u02D6':
                case '\u02D7':
                case '\u02D8':
                case '\u02D9':
                case '\u02DA':
                case '\u02DB':
                    output[at++] = 'B';
                    break;
                case '\u02DC':
                case '\u02DD':
                case '\u02DE':
                case '\u02DF':
                case '\u02E0':
                case '\u02E1':
                case '\u02E2':
                case '\u02E3':
                case '\u02E4':
                case '\u02E5':
                    output[at++] = 'C';
                    output[at++] = 'e';
                    break;
                case '\u02E6':
                case '\u02E7':
                case '\u02E8':
                case '\u02E9':
                case '\u02EA':
                case '\u02EB':
                case '\u02EC':
                case '\u02ED':
                case '\u02EE':
                case '\u02EF':
                    output[at++] = 'D';
                    break;
                case '\u02F0':
                case '\u02F1':
                case '\u02F2':
                case '\u02F3':
                case '\u02F4':
                case '\u02F5':
                case '\u02F6':
                case '\u02F7':
                case '\u02F8':
                case '\u02F9':
                    output[at++] = 'E';
                    break;
                case '\u02FA':
                case '\u02FB':
                case '\u02FC':
                case '\u02FD':
                case '\u02FE':
                case '\u02FF':
                case '\u0300':
                case '\u0301':
                case '\u0302':
                case '\u0303':
                    output[at++] = 'F';
                    break;
                case '\u0304':
                case '\u0305':
                case '\u0306':
                case '\u0307':
                case '\u0308':
                case '\u0309':
                case '\u030A':
                case '\u030B':
                case '\u030C':
                case '\u030D':
                    output[at++] = 'G';
                    break;
                case '\u030E':
                case '\u030F':
                case '\u0310':
                case '\u0311':
                case '\u0312':
                case '\u0313':
                case '\u0314':
                case '\u0315':
                case '\u0316':
                case '\u0317':
                    output[at++] = 'H';
                    output[at++] = 'e';
                    break;
                case '\u0318':
                case '\u0319':
                case '\u031A':
                case '\u031B':
                case '\u031C':
                case '\u031D':
                case '\u031E':
                case '\u031F':
                case '\u0320':
                case '\u0321':
                    output[at++] = 'I';
                    break;
                case '\u0322':
                case '\u0323':
                case '\u0324':
                case '\u0325':
                case '\u0326':
                case '\u0327':
                case '\u0328':
                case '\u0329':
                case '\u032A':
                case '\u032B':
                    output[at++] = 'J';
                    break;
                case '\u032C':
                case '\u032D':
                case '\u032E':
                case '\u032F':
                case '\u0330':
                case '\u0331':
                case '\u0332':
                case '\u0333':
                case '\u0334':
                case '\u0335':
                    output[at++] = 'K';
                    break;
                case '\u0336':
                case '\u0337':
                case '\u0338':
                case '\u0339':
                case '\u033A':
                case '\u033B':
                case '\u033C':
                case '\u033D':
                case '\u033E':
                case '\u033F':
                    output[at++] = 'L';
                    break;
                case '\u0340':
                case '\u0341':
                case '\u0342':
                case '\u0343':
                case '\u0344':
                case '\u0345':
                case '\u0346':
                case '\u0347':
                case '\u0348':
                case '\u0349':
                    output[at++] = 'M';
                    output[at++] = 'e';
                    break;
                case '\u034A':
                case '\u034B':
                case '\u034C':
                case '\u034D':
                case '\u034E':
                case '\u034F':
                case '\u0350':
                case '\u0351':
                case '\u0352':
                case '\u0353':
                    output[at++] = 'N';
                    break;
                case '\u0354':
                case '\u0355':
                case '\u0356':
                case '\u0357':
                case '\u0358':
                case '\u0359':
                case '\u035A':
                case '\u035B':
                case '\u035C':
                case '\u035D':
                    output[at++] = 'O';
                    break;
                case '\u035E':
                case '\u035F':
                case '\u0360':
                case '\u0361':
                case '\u0362':
                case '\u0363':
                case '\u0364':
                case '\u0365':
                case '\u0366':
                case '\u0367':
                    output[at++] = 'P';
                    break;
                case '\u0368':
                case '\u0369':
                case '\u036A':
                case '\u036B':
                case '\u036C':
                case '\u036D':
                case '\u036E':
                case '\u036F':
                case '\u0370':
                case '\u0371':
                    output[at++] = 'Q';
                    break;
                case '\u0372':
                case '\u0373':
                case '\u0374':
                case '\u0375':
                case '\u0376':
                case '\u0377':
                case '\u0378':
                case '\u0379':
                case '\u037A':
                case '\u037B':
                    output[at++] = 'R';
                    output[at++] = 'e';
                    break;
                case '\u037C':
                case '\u037D':
                case '\u037E':
                case '\u037F':
                case '\u0380':
                case '\u0381':
                case '\u0382':
                case '\u0383':
                case '\u0384':
                case '\u0385':
                    output[at++] = 'S';
                    break;
                case '\u0386':
                case '\u0387':
                case '\u0388':
                case '\u0389':
                case '\u038A':
                case '\u038B':
                case '\u038C':
                case '\u038D':
                case '\u038E':
                case '\u038F':
                    output[at++] = 'T';
                    break;
                case '\u0390':
                case '\u0391':
                case '\u0392':
                case '\u0393':
                case '\u0394':
                case '\u0395':
                case '\u0396':
                case '\u0397':
                case '\u0398':
                case '\u0399':
                    output[at++] = 'U';
                    break;
                case '\u039A':
                case '\u039B':
                case '\u039C':
                case '\u039D':
                case '\u039E':
                case '\u039F':
                case '\u03A0':
                case '\u03A1':
                case '\u03A2':
                case '\u03A3':
                    output[at++] = 'V';
                    break;
                case '\u03A4':
                case '\u03A5':
                case '\u03A6':
                case '\u03A7':
                case '\u03A8':
                case '\u03A9':
                case '\u03AA':
                case '\u03AB':
                case '\u03AC':
                case '\u03AD':
                    output[at++] = 'W';
                    output[at++] = 'e';
                    break;
                case '\u03AE':
                case '\u03AF':
                case '\u03B0':
                case '\u03B1':
                case '\u03B2':
                case '\u03B3':
                case '\u03B4':
                case '\u03B5':
                case '\u03B6':
                case '\u03B7':
                    output[at++] = 'X';
                    break;
                case '\u03B8':
                case '\u03B9':
                case '\u03BA':
                case '\u03BB':
                case '\u03BC':
                case '\u03BD':
                case '\u03BE':
                case '\u03BF':
                case '\u03C0':
                case '\u03C1':
                    output[at++] = 'Y';
                    break;
                case '\u03C2':
                case '\u03C3':
                case '\u03C4':
                case '\u03C5':
                case '\u03C6':
                case '\u03C7':
                case '\u03C8':
                case '\u03C9':
                case '\u03CA':
                case '\u03CB':
                    output[at++] = 'Z';
                    break;
                case '\u03CC':
                case '\u03CD':
                case '\u03CE':
                case '\u03CF':
                case '\u03D0':
                case '\u03D1':
                case '\u03D2':
                case '\u03D3':
                case '\u03D4':
                case '\u03D5':
                    output[at++] = 'A';
                    break;
                case '\u03D6':
                case '\u03D7':
                case '\u03D8':
                case '\u03D9':
                case '\u03DA':
                case '\u03DB':
                case '\u03DC':
                case '\u03DD':
                case '\u03DE':
                case '\u03DF':
                    output[at++] = 'B';
                    output[at++] = 'e';
                    break;
                case '\u03E0':
                case '\u03E1':
                case '\u03E2':
                case '\u03E3':
                case '\u03E4':
                case '\u03E5':
                case '\u03E6':
                case '\u03E7':
                case '\u03E8':
                case '\u03E9':
                    output[at++] = 'C';
                    break;
                case '\u03EA':
                case '\u03EB':
                case '\u03EC':
                case '\u03ED':
                case '\u03EE':
                case '\u03EF':
                case '\u03F0':
                case '\u03F1':
                case '\u03F2':
                case '\u03F3':
                    output[at++] = 'D';
                    break;
                case '\u03F4':
                case '\u03F5':
                case '\u03F6':
                case '\u03F7':
                case '\u03F8':
                case '\u03F9':
                case '\u03FA':
                case '\u03FB':
                case '\u03FC':
                case '\u03FD':
                    output[at++] = 'E';
                    break;
                case '\u03FE':
                case '\u03FF':
                case '\u0400':
                case '\u0401':
                case '\u0402':
                case '\u0403':
                case '\u0404':
                case '\u0405':
                case '\u0406':
                case '\u0407':
                    output[at++] = 'F';
                    break;
                case '\u0408':
                case '\u0409':
                case '\u040A':
                case '\u040B':
                case '\u040C':
                case '\u040D':
                case '\u040E':
                case '\u040F':
                case '\u0410':
                case '\u0411':
                    output[at++] = 'G';
                    output[at++] = 'e';
                    break;
                case '\u0412':
                case '\u0413':
                case '\u0414':
                case '\u0415':
                case '\u0416':
                case '\u0417':
                case '\u0418':
                case '\u0419':
                case '\u041A':
                case '\u041B':
                    output[at++] = 'H';
                    break;
                case '\u041C':
                case '\u041D':
                case '\u041E':
                case '\u041F':
                case '\u0420':
                case '\u0421':
                case '\u0422':
                case '\u0423':
                case '\u0424':
                case '\u0425':
                    output[at++] = 'I';
                    break;
                case '\u0426':
                case '\u0427':
                case '\u0428':
                case '\u0429':
                case '\u042A':
                case '\u042B':
                case '\u042C':
                case '\u042D':
                case '\u042E':
                case '\u042F':
                    output[at++] = 'J';
                    break;
                case '\u0430':
                case '\u0431':
                case '\u0432':
                case '\u0433':
                case '\u0434':
                case '\u0435':
                case '\u0436':
                case '\u0437':
                case '\u0438':
                case '\u0439':
                    output[at++] = 'K';
                    break;
                case '\u043A':
                case '\u043B':
                case '\u043C':
                case '\u043D':
                case '\u043E':
                case '\u043F':
                case '\u0440':
                case '\u0441':
                case '\u0442':
                case '\u0443':
                    output[at++] = 'L';
                    output[at++] = 'e';
                    break;
                case '\u0444':
                case '\u0445':
                case '\u0446':
                case '\u0447':
                case '\u0448':
                case '\u0449':
                case '\u044A':
                case '\u044B':
                case '\u044C':
                case '\u044D':
                    output[at++] = 'M';
                    break;
                case '\u044E':
                case '\u044F':
                case '\u0450':
                case '\u0451':
                case '\u0452':
                case '\u0453':
                case '\u0454':
                case '\u0455':
                case '\u0456':
                case '\u0457':
                    output[at++] = 'N';
                    break;
                case '\u0458':
                case '\u0459':
                case '\u045A':
                case '\u045B':
                case '\u045C':
                case '\u045D':
                case '\u045E':
                case '\u045F':
                case '\u0460':
                case '\u0461':
                    output[at++] = 'O';
                    break;
                case '\u0462':
                case '\u0463':
                case '\u0464':
                case '\u0465':
                case '\u0466':
                case '\u0467':
                case '\u0468':
                case '\u0469':
                case '\u046A':
                case '\u046B':
                    output[at++] = 'P';
                    break;
                case '\u046C':
                case '\u046D':
                case '\u046E':
                case '\u046F':
                case '\u0470':
                case '\u0471':
                case '\u0472':
                case '\u0473':
                case '\u0474':
                case '\u0475':
                    output[at++] = 'Q';
                    output[at++] = 'e';
                    break;
                case '\u0476':
                case '\u0477':
                case '\u0478':
                case '\u0479':
                case '\u047A':
                case '\u047B':
                case '\u047C':
                case '\u047D':
                case '\u047E':
                case '\u047F':
                    output[at++] = 'R';
                    break;
                case '\u0480':
                case '\u0481':
                case '\u0482':
                case '\u0483':
                case '\u0484':
                case '\u0485':
                case '\u0486':
                case '\u0487':
                case '\u0488':
                case '\u0489':
                    output[at++] = 'S';
                    break;
                case '\u048A':
                case '\u048B':
                case '\u048C':
                case '\u048D':
                case '\u048E':
                case '\u048F':
                case '\u0490':
                case '\u0491':
                case '\u0492':
                case '\u0493':
                    output[at++] = 'T';
                    break;
                case '\u0494':
                case '\u0495':
                case '\u0496':
                case '\u0497':
                case '\u0498':
                case '\u0499':
                case '\u049A':
                case '\u049B':
                case '\u049C':
                case '\u049D':
                    output[at++] = 'U';
                    break;
                case '\u049E':
                case '\u049F':
                case '\u04A0':
                case '\u04A1':
                case '\u04A2':
                case '\u04A3':
                case '\u04A4':
                case '\u04A5':
                case '\u04A6':
                case '\u04A7':
                    output[at++] = 'V';
                    output[at++] = 'e';
                    break;
                case '\u04A8':
                case '\u04A9':
                case '\u04AA':
                case '\u04AB':
                case '\u04AC':
                case '\u04AD':
                case '\u04AE':
                case '\u04AF':
                case '\u04B0':
                case '\u04B1':
                    output[at++] = 'W';
                    break;
                case '\u04B2':
                case '\u04B3':
                case '\u04B4':
                case '\u04B5':
                case '\u04B6':
                case '\u04B7':
                case '\u04B8':
                case '\u04B9':
                case '\u04BA':
                case '\u04BB':
                    output[at++] = 'X';
                    break;
                case '\u04BC':
                case '\u04BD':
                case '\u04BE':
                case '\u04BF':
                case '\u04C0':
                case '\u04C1':
                case '\u04C2':
                case '\u04C3':
                case '\u04C4':
                case '\u04C5':
                    output[at++] = 'Y';
                    break;
                case '\u04C6':
                case '\u04C7':
                case '\u04C8':
                case '\u04C9':
                case '\u04CA':
                case '\u04CB':
                case '\u04CC':
                case '\u04CD':
                case '\u04CE':
                case '\u04CF':
                    output[at++] = 'Z';
                    break;
                case '\u04D0':
                case '\u04D1':
                case '\u04D2':
                case '\u04D3':
                case '\u04D4':
                case '\u04D5':
                case '\u04D6':
                case '\u04D7':
                case '\u04D8':
                case '\u04D9':
                    output[at++] = 'A';
                    output[at++] = 'e';
                    break;
                case '\u04DA':
                case '\u04DB':
                case '\u04DC':
                case '\u04DD':
                case '\u04DE':
                case '\u04DF':
                case '\u04E0':
                case '\u04E1':
                case '\u04E2':
                case '\u04E3':
                    output[at++] = 'B';
                    break;
                case '\u04E4':
                case '\u04E5':
                case '\u04E6':
                case '\u04E7':
                case '\u04E8':
                case '\u04E9':
                case '\u04EA':
                case '\u04EB':
                case '\u04EC':
                case '\u04ED':
                    output[at++] = 'C';
                    break;
                case '\u04EE':
                case '\u04EF':
                case '\u04F0':
                case '\u04F1':
                case '\u04F2':
                case '\u04F3':
                case '\u04F4':
                case '\u04F5':
                case '\u04F6':
                case '\u04F7':
                    output[at++] = 'D';
                    break;
                case '\u04F8':
                case '\u04F9':
                case '\u04FA':
                case '\u04FB':
                case '\u04FC':
                case '\u04FD':
                case '\u04FE':
                case '\u04FF':
                case '\u0500':
                case '\u0501':
                    output[at++] = 'E';
                    break;
                case '\u0502':
                case '\u0503':
                case '\u0504':
                case '\u0505':
                case '\u0506':
                case '\u0507':
                case '\u0508':
                case '\u0509':
                case '\u050A':
                case '\u050B':
                    output[at++] = 'F';
                    output[at++] = 'e';
                    break;
                case '\u050C':
                case '\u050D':
                case '\u050E':
                case '\u050F':
                case '\u0510':
                case '\u0511':
                case '\u0512':
                case '\u0513':
                case '\u0514':
                case '\u0515':
                    output[at++] = 'G';
                    break;
                case '\u0516':
                case '\u0517':
                case '\u0518':
                case '\u0519':
                case '\u051A':
                case '\u051B':
                case '\u051C':
                case '\u051D':
                case '\u051E':
                case '\u051F':
                    output[at++] = 'H';
                    break;
                case '\u0520':
                case '\u0521':
                case '\u0522':
                case '\u0523':
                case '\u0524':
                case '\u0525':
                case '\u0526':
                case '\u0527':
                case '\u0528':
                case '\u0529':
                    output[at++] = 'I';
                    break;
                case '\u052A':
                case '\u052B':
                case '\u052C':
                case '\u052D':
                case '\u052E':
                case '\u052F':
                case '\u0530':
                case '\u0531':
                case '\u0532':
                case '\u0533':
                    output[at++] = 'J';
                    break;
                case '\u0534':
                case '\u0535':
                case '\u0536':
                case '\u0537':
                case '\u0538':
                case '\u0539':
                case '\u053A':
                case '\u053B':
                case '\u053C':
                case '\u053D':
                    output[at++] = 'K';
                    output[at++] = 'e';
                    break;
                case '\u053E':
                case '\u053F':
                case '\u0540':
                case '\u0541':
                case '\u0542':
                case '\u0543':
                case '\u0544':
                case '\u0545':
                case '\u0546':
                case '\u0547':
                    output[at++] = 'L';
                    break;
                case '\u0548':
                case '\u0549':
                case '\u054A':
                case '\u054B':
                case '\u054C':
                case '\u054D':
                case '\u054E':
                case '\u054F':
                case '\u0550':
                case '\u0551':
                    output[at++] = 'M';
                    break;
                case '\u0552':
                case '\u0553':
                case '\u0554':
                case '\u0555':
                case '\u0556':
                case '\u0557':
                case '\u0558':
                case '\u0559':
                case '\u055A':
                case '\u055B':
                    output[at++] = 'N';
                    break;
                case '\u055C':
                case '\u055D':
                case '\u055E':
                case '\u055F':
                case '\u0560':
                case '\u0561':
                case '\u0562':
                case '\u0563':
                case '\u0564':
                case '\u0565':
                    output[at++] = 'O';
                    break;
                case '\u0566':
                case '\u0567':
                case '\u0568':
                case '\u0569':
                case '\u056A':
                case '\u056B':
                case '\u056C':
                case '\u056D':
                case '\u056E':
                case '\u056F':
                    output[at++] = 'P';
                    output[at++] = 'e';
                    break;
                case '\u0570':
                case '\u0571':
                case '\u0572':
                case '\u0573':
                case '\u0574':
                case '\u0575':
                case '\u0576':
                case '\u0577':
                case '\u0578':
                case '\u0579':
                    output[at++] = 'Q';
                    break;
                case '\u057A':
                case '\u057B':
                case '\u057C':
                case '\u057D':
                case '\u057E':
                case '\u057F':
                case '\u0580':
                case '\u0581':
                case '\u0582':
                case '\u0583':
                    output[at++] = 'R';
                    break;
                case '\u0584':
                case '\u0585':
                case '\u0586':
                case '\u0587':
                case '\u0588':
                case '\u0589':
                case '\u058A':
                case '\u058B':
                case '\u058C':
                case '\u058D':
                    output[at++] = 'S';
                    break;
                case '\u058E':
                case '\u058F':
                case '\u0590':
                case '\u0591':
                case '\u0592':
                case '\u0593':
                case '\u0594':
                case '\u0595':
                case '\u0596':
                case '\u0597':
                    output[at++] = 'T';
                    break;
                case '\u0598':
                case '\u0599':
                case '\u059A':
                case '\u059B':
                case '\u059C':
                case '\u059D':
                case '\u059E':
                case '\u059F':
                case '\u05A0':
                case '\u05A1':
                    output[at++] = 'U';
                    output[at++] = 'e';
                    break;
                case '\u05A2':
                case '\u05A3':
                case '\u05A4':
                case '\u05A5':
                case '\u05A6':
                case '\u05A7':
                case '\u05A8':
                case '\u05A9':
                case '\u05AA':
                case '\u05AB':
                    output[at++] = 'V';
                    break;
                case '\u05AC':
                case '\u05AD':
                case '\u05AE':
                case '\u05AF':
                case '\u05B0':
                case '\u05B1':
                case '\u05B2':
                case '\u05B3':
                case '\u05B4':
                case '\u05B5':
                    output[at++] = 'W';
                    break;
                case '\u05B6':
                case '\u05B7':
                case '\u05B8':
                case '\u05B9':
                case '\u05BA':
                case '\u05BB':
                case '\u05BC':
                case '\u05BD':
                case '\u05BE':
                case '\u05BF':
                    output[at++] = 'X';
                    break;
                case '\u05C0':
                case '\u05C1':
                case '\u05C2':
                case '\u05C3':
                case '\u05C4':
                case '\u05C5':
                case '\u05C6':
                case '\u05C7':
                case '\u05C8':
                case '\u05C9':
                    output[at++] = 'Y';
                    break;
                case '\u05CA':
                case '\u05CB':
                case '\u05CC':
                case '\u05CD':
                case '\u05CE':
                case '\u05CF':
                case '\u05D0':
                case '\u05D1':
                case '\u05D2':
                case '\u05D3':
                    output[at++] = 'Z';
                    output[at++] = 'e';
                    break;
                case '\u05D4':
                case '\u05D5':
                case '\u05D6':
                case '\u05D7':
                case '\u05D8':
                case '\u05D9':
                case '\u05DA':
                case '\u05DB':
                case '\u05DC':
                case '\u05DD':
                    output[at++] = 'A';
                    break;
                case '\u05DE':
                case '\u05DF':
                case '\u05E0':
                case '\u05E1':
                case '\u05E2':
                case '\u05E3':
                case '\u05E4':
                case '\u05E5':
                case '\u05E6':
                case '\u05E7':
                    output[at++] = 'B';
                    break;
                default:
                    output[at++] = c;
                    break;
            }
        }

        return at;
    }
}
